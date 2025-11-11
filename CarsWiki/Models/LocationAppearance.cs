namespace CarsWiki.Models
{
    public class LocationAppearance
    {
        public int LocationId { get; set; }
        public Location Location { get; set; }

        public int AppearanceId { get; set; }
        public Appearance Appearance { get; set; }
    }
}
