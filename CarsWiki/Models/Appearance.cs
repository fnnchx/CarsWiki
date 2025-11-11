using Microsoft.AspNetCore.Identity;

namespace CarsWiki.Models
{
    public class Appearance
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? Year { get; set; }

        public List<CharacterAppearance>? CharacterAppearances { get; set; }
        public List<int>? AppearanceIds { get; set; }
        public List<int>? LocationIds { get; set; }
        public List<LocationAppearance>? LocationAppearances { get; set; }

        public string? AuthorId { get; set; }
        public IdentityUser? Author { get; set; }

        public byte[]? ImageData { get; set; }
        public string? ImageMimeType { get; set; }
    }
}
