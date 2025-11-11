namespace CarsWiki.Models
{
    public class CharacterAppearance
    {
        public int CharacterId { get; set; }
        public Character Character { get; set; }

        public int AppearanceId { get; set; }
        public Appearance Appearance { get; set; }
    }
}
