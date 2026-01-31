
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Cat.Services;

public class CatImg
{
    private const int TotalCats = 10;
    private const int ApiFetchLimit = 60;
    private static readonly HttpClient HttpClient = new();
    private List<Cat.Model.Cat> cats;

    public CatImg()
    {
        cats = LoadCats();
    }

    public IReadOnlyList<Cat.Model.Cat> GetAll() => cats;

    public void Reset()
    {
        cats = LoadCats();
    }

    private static List<Cat.Model.Cat> LoadCats()
    {
        try
        {
            var apiCats = HttpClient
                .GetFromJsonAsync<List<CataasCat>>($"https://cataas.com/api/cats?limit={ApiFetchLimit}")
                .GetAwaiter()
                .GetResult();

            if (apiCats != null && apiCats.Count > 0)
            {
                var mapped = apiCats
                    .Where(cat => !string.IsNullOrWhiteSpace(cat.Id))
                    .ToList();

                if (mapped.Count > 0)
                {
                    mapped = Shuffle(mapped);
                }

                var selected = mapped
                    .Take(TotalCats)
                    .Select((cat, index) => new Cat.Model.Cat
                    {
                        Id = index + 1,
                        ImageUrl = $"https://cataas.com/cat/{cat.Id}?width=600&height=800"
                    })
                    .ToList();

                if (selected.Count > 0)
                {
                    return selected;
                }
            }
        }
        catch
        {
            // Fall through to empty list
        }
        return new List<Cat.Model.Cat>();
    }

    private static List<T> Shuffle<T>(List<T> source)
    {
        var rng = Random.Shared;
        for (var i = source.Count - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (source[i], source[j]) = (source[j], source[i]);
        }

        return source;
    }

    private sealed class CataasCat
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}