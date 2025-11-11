using Microsoft.AspNetCore.Identity;
namespace CarsWiki.Models
{
    public class Location
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Appearance? FirstAppearance { get; set; }

        public List<LocationAppearance>? LocationAppearances { get; set; }
        public List<CharacterLocation>? CharacterLocations { get; set; }

        public byte[]? ImageData { get; set; }
        public string? ImageMimeType { get; set; }

        public List<Character>? Characters { get; set; }

        public string? AuthorId { get; set; }
        public IdentityUser? Author { get; set; }
    }
}