namespace CarsWiki.Models
{
    public class SearchViewModel
    {
        public string SearchTerm { get; set; }

        public List<Character> Characters { get; set; } = new();
        public List<Appearance> Appearances { get; set; } = new();
        public List<Location> Locations { get; set; } = new();
    }
}
