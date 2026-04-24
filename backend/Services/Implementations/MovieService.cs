using neneticket_backend.Data;
using neneticket_backend.DTO.Movies;
using neneticket_backend.Models;
using neneticket_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace neneticket_backend.Services.Implementations
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepo;
        private readonly ApplicationDbContext _context;

        public MovieService(IMovieRepository movieRepo, ApplicationDbContext context)
        {
            _movieRepo = movieRepo;
            _context = context;
        }

        private MovieDto MapToDto(Movie movie)
        {
            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                DurationInMinutes = movie.DurationInMinutes,
                Language = movie.Language,
                ReleaseDate = movie.ReleaseDate ?? DateTime.Now,
                PosterUrl = movie.PosterUrl,
                TrailerUrl = movie.TrailerUrl,
                Actors = movie.Actors,

                Genres = movie.MovieGenres?
                    .Select(mg => mg.Genre?.Name ?? "Unknown")
                    .ToList() ?? new List<string>()
            };
        }

        public async Task<IEnumerable<MovieDto>> GetMoviesAsync(string? search)
        {
            var movies = await _movieRepo.GetAllAsync(search);
            return movies.Select(m => MapToDto(m));
        }

        public async Task<MovieDto?> GetMovieDetailAsync(int id)
        {
            var movie = await _movieRepo.GetByIdAsync(id);
            return movie != null ? MapToDto(movie) : null;
        }

        public async Task<IEnumerable<MovieDto>> GetHotMoviesAsync()
        {
            var movies = await _movieRepo.GetHotMoviesAsync(10);
            return movies.Select(m => MapToDto(m));
        }

        public async Task<MovieDto> CreateMovieAsync(CreateMovieDto dto)
        {
            var movie = new Movie
            {
                Title = dto.Title,
                Description = dto.Description,
                DurationInMinutes = dto.DurationInMinutes,
                Language = dto.Language,
                ReleaseDate = dto.ReleaseDate,
                PosterUrl = dto.PosterUrl,
                TrailerUrl = dto.TrailerUrl,
                Actors = dto.Actors,
                IsActive = true
            };

            await _movieRepo.AddAsync(movie);
            await _movieRepo.SaveChangesAsync();

            if (dto.GenreIds != null && dto.GenreIds.Any())
            {
                foreach (var genreId in dto.GenreIds)
                {
                    _context.MovieGenres.Add(new MovieGenre
                    {
                        MovieId = movie.Id,
                        GenreId = genreId
                    });
                }
                await _context.SaveChangesAsync();
            }

            return MapToDto(movie);
        }

        public async Task<bool> RemoveMovieAsync(int id)
        {
            var movie = await _movieRepo.GetByIdAsync(id);
            if (movie == null) return false;
            bool hasBookings = await _movieRepo.HasAnyBookingsAsync(id);
            if (hasBookings)
            {
                throw new InvalidOperationException("Không thể xóa phim này vì đã có người đặt vé.");
            }

            _movieRepo.Delete(movie);
            return await _movieRepo.SaveChangesAsync();
        }

        public async Task<bool> UpdateMovieAsync(int id, UpdateMovieDto dto)
        {
            var movie = await _context.Movies
                .Include(m => m.MovieGenres)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return false;

            movie.Title = dto.Title;
            movie.Description = dto.Description;
            movie.DurationInMinutes = dto.DurationInMinutes;
            movie.Language = dto.Language;
            movie.ReleaseDate = dto.ReleaseDate;
            movie.PosterUrl = dto.PosterUrl;
            movie.TrailerUrl = dto.TrailerUrl;

            movie.Actors = dto.Actors;
            movie.UpdatedAt = DateTime.Now;

            if (dto.GenreIds != null)
            {
                _context.MovieGenres.RemoveRange(movie.MovieGenres);

                foreach (var genreId in dto.GenreIds)
                {
                    _context.MovieGenres.Add(new MovieGenre
                    {
                        MovieId = movie.Id,
                        GenreId = genreId
                    });
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }
    }
}