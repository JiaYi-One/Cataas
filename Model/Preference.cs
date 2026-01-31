namespace Cat.Model
{
    public enum PreferenceType
    {
        Like,
        Dislike,
        
    }

    public class PreferenceCat
    {
        public int CatId { get; set; }
        public PreferenceType Preference {  get; set; }
    }
}
