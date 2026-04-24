namespace neneticket_backend.DTO.Movies
{
    public class CreateMovieDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Actors { get; set; }
        public int DurationInMinutes { get; set; }
        public string? Language { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? PosterUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public List<int> GenreIds { get; set; } = new();
    }
}
