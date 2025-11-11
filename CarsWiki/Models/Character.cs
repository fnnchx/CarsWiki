using Microsoft.AspNetCore.Identity;

namespace CarsWiki.Models
{
    public class Character
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PrototypeVehicle { get; set; }
        public string? FirstAppearanceId { get; set; }
        public string? AppearanceIds { get; set; }
        public string? LocationIds { get; set; }
        public Appearance? FirstAppearance { get; set; }

        public List<CharacterAppearance>? CharacterAppearances { get; set; }
        public List<CharacterLocation>? CharacterLocations { get; set; }

        public string? VoiceActors { get; set; }

        public List<Location>? Locations { get; set; }

        public string? AuthorId { get; set; }
        public IdentityUser? Author { get; set; }

        public byte[]? ImageData { get; set; }
        public string? ImageMimeType { get; set; }
    }
}
