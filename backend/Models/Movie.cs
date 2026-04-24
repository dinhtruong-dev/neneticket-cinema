namespace neneticket_backend.Models
{
    public class Movie : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationInMinutes { get; set; }
        public string? Actors { get; set; } 
        public string? Language { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? PosterUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public virtual ICollection<MovieGenre>? MovieGenres { get; set; }
    }
}