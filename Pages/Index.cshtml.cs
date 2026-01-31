using Cat.Model;
using Cat.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cat.Pages
{
    public class IndexModel : PageModel
    {
        private readonly CatImg _catImg;

        public IndexModel(CatImg catImg)
        {
            _catImg = catImg;
        }

        public IReadOnlyList<Cat.Model.Cat> Cats { get; private set; } = Array.Empty<Cat.Model.Cat>();

        public Cat.Model.Cat? CurrentCat { get; private set; }

        public int Index { get; private set; }

        public int TotalCats => Cats.Count;

        public int CurrentNumber => Index + 1;

        public bool IsComplete { get; private set; }

        public List<Cat.Model.Cat> LikedCats { get; private set; } = new();

        [BindProperty]
        public int catId { get; set; }

        [BindProperty]
        public int nextIndex { get; set; }

        [BindProperty]
        public string? preference { get; set; }

        [BindProperty]
        public string LikedIds { get; set; } = string.Empty;

        public void OnGet()
        {
            _catImg.Reset();
            Cats = _catImg.GetAll();
            Index = 0;
            IsComplete = false;
            LikedCats = new List<Cat.Model.Cat>();
            LikedIds = string.Empty;

            if (Cats.Count > 0)
            {
                CurrentCat = Cats[0];
            }
        }

        public void OnPost()
        {
            Cats = _catImg.GetAll();

            var likedIdSet = ParseLikedIds(LikedIds);

            if (!string.IsNullOrWhiteSpace(preference) &&
                preference.Equals(nameof(PreferenceType.Like), StringComparison.OrdinalIgnoreCase))
            {
                likedIdSet.Add(catId);
            }

            Index = nextIndex;

            if (Index >= Cats.Count)
            {
                IsComplete = true;
                LikedCats = Cats
                    .Where(c => likedIdSet.Contains(c.Id))
                    .ToList();

                LikedIds = string.Join(",", likedIdSet);
                return;
            }

            IsComplete = false;
            LikedIds = string.Join(",", likedIdSet);
            CurrentCat = Cats[Index];
        }

        private static HashSet<int> ParseLikedIds(string? likedIds)
        {
            var set = new HashSet<int>();

            if (string.IsNullOrWhiteSpace(likedIds))
            {
                return set;
            }

            var parts = likedIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var part in parts)
            {
                if (int.TryParse(part, out var id))
                {
                    set.Add(id);
                }
            }

            return set;
        }
    }
}
