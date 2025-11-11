namespace CarsWiki.Models
{
    public class CharacterLocation
    {
        public int CharacterId { get; set; }
        public Character Character { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }
    }
}
