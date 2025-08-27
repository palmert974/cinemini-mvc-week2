namespace Cinemini.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; // default to avoid null warnings
        public string Genre { get; set; } = string.Empty; // default to avoid null warnings
        public int ReleaseYear { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsClassic { get; set; }
    }
}
