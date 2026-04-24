using neneticket_backend.Data;
using neneticket_backend.Models;
using neneticket_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace neneticket_backend.Repositories.Implementations
{
    public class MovieRepository : IMovieRepository
    {
        private readonly ApplicationDbContext _context;
        public MovieRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Movie>> GetAllAsync(string? search)
        {
            var query = _context.Movies
                .Include(m => m.MovieGenres)
                .ThenInclude(mg => mg.Genre)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();
                query = query.Where(m => m.Title.ToLower().Contains(searchLower));
            }

            query = query.OrderByDescending(m => m.Id);

            return await query.ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id) =>
            await _context.Movies
                .Include(m => m.MovieGenres)
                .ThenInclude(mg => mg.Genre)
                .AsNoTracking() 
                .FirstOrDefaultAsync(m => m.Id == id);

        // MovieRepository.cs
        public async Task<IEnumerable<Movie>> GetHotMoviesAsync(int count)
        {
            return await _context.Movies
                .Include(m => m.MovieGenres)
                .ThenInclude(mg => mg.Genre)
                .Where(m => m.IsActive == true)
                .OrderByDescending(m => m.Id) // Phim nào tạo sau cùng (ID lớn nhất) là hot nhất
                .Take(count)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<bool> HasAnyBookingsAsync(int movieId)
        {
            return await _context.Bookings
                .AnyAsync(b => b.Showtime.MovieId == movieId && b.Status != "Cancelled");
        }

        public async Task AddAsync(Movie movie) => await _context.Movies.AddAsync(movie);

        public void Update(Movie movie) => _context.Movies.Update(movie);

        public void Delete(Movie movie) => _context.Movies.Remove(movie);

        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
    }
}