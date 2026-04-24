using neneticket_backend.Data;
using neneticket_backend.DTO.Seats;
using neneticket_backend.DTO.Showtimes;
using neneticket_backend.Models;
using Microsoft.EntityFrameworkCore;

public class ShowtimeService : IShowtimeService
{
    private readonly IShowtimeRepository _repo;
    private readonly ApplicationDbContext _context;

    public ShowtimeService(IShowtimeRepository repo, ApplicationDbContext context)
    {
        _repo = repo;
        _context = context;
    }

    private ShowtimeDto MapToDto(Showtime s)
    {
        var now = DateTime.Now;

        string status;

        if (s.EndTime <= now)
            status = "Ended";
        else if (s.StartTime <= now)
            status = "NowShowing";
        else
            status = "Coming";

        return new ShowtimeDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            MovieTitle = s.Movie?.Title ?? "N/A",
            RoomId = s.RoomId,
            RoomName = s.Room?.Name ?? "N/A",
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            BasePrice = s.BasePrice,
            IsActive = s.IsActive,
            Status = status 
        };
    }

    public async Task<IEnumerable<ShowtimeDto>> GetAllAsync()
    {
        var showtimes = await _repo.GetAllAsync();
        return showtimes.Select(s => MapToDto(s));
    }

    public async Task<ShowtimeDto?> GetByIdAsync(int id)
    {
        var showtime = await _repo.GetByIdAsync(id);
        return showtime != null ? MapToDto(showtime) : null;
    }

    public async Task<ShowtimeDto> CreateAsync(CreateShowtimeDto dto)
    {
        bool isConflict = await _context.Showtimes.AnyAsync(s =>
            s.RoomId == dto.RoomId &&
            s.IsActive &&
            dto.StartTime < s.EndTime &&
            dto.EndTime > s.StartTime
        );

        if (isConflict)
            throw new Exception("Phòng này đã có suất chiếu khác trong khoảng thời gian bạn chọn!");

        var showtime = new Showtime
        {
            MovieId = dto.MovieId,
            RoomId = dto.RoomId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            BasePrice = dto.BasePrice,
            IsActive = true,
            CreatedAt = DateTime.Now 
        };

        await _repo.AddAsync(showtime);
        await _repo.SaveChangesAsync();

        var createdShowtime = await _repo.GetByIdAsync(showtime.Id);
        return MapToDto(createdShowtime!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateShowtimeDto dto)
    {
        var showtime = await _repo.GetByIdAsync(id);
        if (showtime == null) return false;

        bool isConflict = await _context.Showtimes.AnyAsync(s =>
            s.Id != id &&
            s.RoomId == dto.RoomId &&
            s.IsActive &&
            dto.StartTime < s.EndTime &&
            dto.EndTime > s.StartTime
        );

        if (isConflict)
            throw new Exception("Phòng này đã có suất chiếu khác trong khoảng thời gian này!");

        showtime.MovieId = dto.MovieId;
        showtime.RoomId = dto.RoomId;
        showtime.StartTime = dto.StartTime;
        showtime.EndTime = dto.EndTime;
        showtime.BasePrice = dto.BasePrice;
        showtime.UpdatedAt = DateTime.Now; 

        _repo.Update(showtime);
        return await _repo.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var showtime = await _context.Showtimes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (showtime == null) return false;

        bool hasBookedSeats = await _context.Tickets.AnyAsync(t => t.ShowtimeId == id);

        if (hasBookedSeats)
        {
            throw new Exception("Không thể xóa suất chiếu này vì đã có ghế được đặt hoặc đang giữ chỗ!");
        }

        _context.Showtimes.Remove(showtime);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var showtime = await _context.Showtimes.FirstOrDefaultAsync(s => s.Id == id);

        if (showtime == null) return false;

        if (!showtime.IsActive)
            throw new Exception("Suất chiếu này đã bị khóa từ trước!");

        showtime.IsActive = false;
        showtime.UpdatedAt = DateTime.Now;

        _context.Showtimes.Update(showtime);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> ActivateAsync(int id)
    {
        var showtime = await _context.Showtimes.FirstOrDefaultAsync(s => s.Id == id);

        if (showtime == null) return false;

        if (showtime.IsActive)
            throw new Exception("Suất chiếu này hiện đang hoạt động!");

        showtime.IsActive = true;
        showtime.UpdatedAt = DateTime.Now;

        _context.Showtimes.Update(showtime);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<ShowtimeDto>> GetActiveShowtimesAsync()
    {
        var now = DateTime.Now;

        var showtimes = await _context.Showtimes
            .Include(s => s.Movie)
            .Include(s => s.Room)
            .Where(s =>
                s.IsActive &&
                s.EndTime > now 
            )
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        return showtimes.Select(s => MapToDto(s));
    }

    public async Task<List<SeatStatusDto>> GetSeatsStatusAsync(int showtimeId)
    {
        var showtime = await _repo.GetByIdAsync(showtimeId);
        if (showtime == null || showtime.Room == null)
            return new List<SeatStatusDto>();

        var bookedSeatIds = await _context.Tickets
            .Include(t => t.Booking)
            .Where(t =>
                t.Booking.ShowtimeId == showtimeId &&
                t.Booking.Status != "Cancelled"
            )
            .Select(t => t.SeatId)
            .ToListAsync();

        return showtime.Room.Seats.Select(s => new SeatStatusDto
        {
            Id = s.Id,
            Name = $"{s.Row}{s.Number}",
            Type = s.SeatType,
            Price = s.SeatType == "VIP" || s.SeatType == "Sweetbox"
                ? showtime.BasePrice * 1.5m  
                : showtime.BasePrice,        
            IsBooked = bookedSeatIds.Contains(s.Id)
        }).ToList();
    }
}