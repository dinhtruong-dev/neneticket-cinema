using neneticket_backend.Data;
using neneticket_backend.DTO.Bookings;
using neneticket_backend.DTO.Ticket;
using neneticket_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace neneticket_backend.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Booking> CreateAsync(CreateBookingDto dto, string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (dto == null)
                    throw new Exception("DTO null");

                if (dto.SeatIds == null || !dto.SeatIds.Any())
                    throw new Exception("Danh sách ghế trống");

                if (dto.ShowtimeId <= 0)
                    throw new Exception("Showtime không hợp lệ");

                var expiredTickets = await _context.Tickets
                    .Where(t => t.Status == "Holding" && t.HoldExpiredAt < DateTime.Now)
                    .ToListAsync();

                

                foreach (var t in expiredTickets)
                {
                    t.Status = "Cancelled";
                }
                await _context.SaveChangesAsync();

                var showtime = await _context.Showtimes
                    .Include(s => s.Room)
                    .FirstOrDefaultAsync(x => x.Id == dto.ShowtimeId);

                if (showtime == null) throw new Exception("Suất chiếu không tồn tại");

                var seats = await _context.Seats
                    .Where(s => dto.SeatIds.Contains(s.Id))
                    .ToListAsync();

                if (seats.Count != dto.SeatIds.Count)
                    throw new Exception("Có ghế không hợp lệ");

                if (seats.Any(s => s.RoomId != showtime.RoomId))
                    throw new Exception("Ghế không thuộc phòng chiếu này");

                var bookedSeats = await _context.Tickets
                    .Include(t => t.Booking)
                    .Where(t =>
                        t.ShowtimeId == dto.ShowtimeId &&
                        dto.SeatIds.Contains(t.SeatId) &&
                        (
                            t.Status == "Booked" ||
                            (
                                t.Status == "Holding" &&
                                t.HoldExpiredAt > DateTime.Now &&
                                t.Booking.UserId != userId 
                            )
                        )
                    )
                    .Select(t => t.SeatId)
                    .ToListAsync();

                if (bookedSeats.Any())
                    throw new Exception($"Ghế đã có người đặt: {string.Join(",", bookedSeats)}");

                decimal totalAmount = 0;

                foreach (var seat in seats)
                {
                    decimal price = showtime.BasePrice;

                    var type = seat.SeatType?.ToLower();

                    if (type == "vip" || type == "sweetbox")
                        price *= 1.5m;

                    totalAmount += price;
                }

                var booking = new Booking
                {
                    ShowtimeId = dto.ShowtimeId,
                    UserId = userId,
                    Status = "Pending",
                    TotalAmount = totalAmount,
                    PaymentMethod = dto.PaymentMethod,
                    BookingCode = GenerateBookingCode(),
                    CreatedAt = DateTime.Now
                };

                await _context.Bookings.AddAsync(booking);
                await _context.SaveChangesAsync();

                var tickets = seats.Select(seat =>
                {
                    decimal price = showtime.BasePrice;

                    var type = seat.SeatType?.ToLower();

                    if (type == "vip" || type == "sweetbox")
                        price *= 1.5m;

                    return new Ticket
                    {
                        BookingId = booking.Id,
                        ShowtimeId = dto.ShowtimeId,
                        SeatId = seat.Id,
                        Price = price,
                        Status = "Holding",
                        HoldExpiredAt = DateTime.Now.AddMinutes(10)
                    };
                }).ToList();

                await _context.Tickets.AddRangeAsync(tickets);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return booking;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> ConfirmPaymentAsync(int bookingId, string transactionNo)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var booking = await _context.Bookings.FindAsync(bookingId);
                if (booking == null || booking.Status == "Paid") return false;

                booking.Status = "Paid";
                booking.UpdatedAt = DateTime.Now;

                var tickets = await _context.Tickets.Where(t => t.BookingId == bookingId).ToListAsync();
                foreach (var t in tickets)
                {
                    t.Status = "Booked"; 
                }

                var payment = new PaymentTransaction
                {
                    BookingId = bookingId,
                    UserId = booking.UserId,
                    ExternalTransactionId = transactionNo,
                    Amount = booking.TotalAmount,
                    Status = "Success",
                    PaymentMethod = "VNPay",
                    CreatedAt = DateTime.Now
                };

                await _context.PaymentTransactions.AddAsync(payment);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> CancelPaymentAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null || booking.Status == "Paid") return false;

            booking.Status = "Cancelled";
            var tickets = await _context.Tickets.Where(t => t.BookingId == bookingId).ToListAsync();
            foreach (var t in tickets) t.Status = "Cancelled";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task CleanupExpiredBookingsAsync()
        {
            var expiredTickets = await _context.Tickets
                .Where(t => t.Status == "Holding" && t.HoldExpiredAt < DateTime.Now)
                .ToListAsync();

            if (!expiredTickets.Any()) return;

            foreach (var t in expiredTickets) t.Status = "Cancelled";

            var bookingIds = expiredTickets.Select(t => t.BookingId).Distinct().ToList();
            var expiredBookings = await _context.Bookings
                .Where(b => bookingIds.Contains(b.Id) && b.Status == "Pending")
                .ToListAsync();

            foreach (var b in expiredBookings) b.Status = "Cancelled";

            await _context.SaveChangesAsync();
        }

        public async Task<BookingDto> GetBookingDetailsAsync(int bookingId, string userId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Showtime).ThenInclude(s => s.Movie)
                .Include(b => b.Showtime).ThenInclude(s => s.Room)
                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId); 

            if (booking == null) throw new Exception("Không tìm thấy đơn hàng hoặc bạn không có quyền xem đơn này");

            return new BookingDto
            {
                Id = booking.Id,
                MovieTitle = booking.Showtime?.Movie?.Title ?? "N/A",
                RoomName = booking.Showtime?.Room?.Name ?? "N/A",
                StartTime = booking.Showtime?.StartTime ?? DateTime.Now,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt,
                PaymentMethod = booking.PaymentMethod,

                
                Tickets = booking.Tickets?.Select(t => new TicketDto
                {
                    Id = t.Id,
                    SeatName = $"{t.Seat.Row}{t.Seat.Number}",
                    SeatType = t.Seat.SeatType,
                    Price = t.Price,
                    Status = t.Status
                }).ToList() ?? new List<TicketDto>()
            };
        }

        public async Task<IEnumerable<BookingDto>> GetAllAsync()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Showtime).ThenInclude(s => s.Movie)
                .Include(b => b.Showtime).ThenInclude(s => s.Room)
                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return bookings.Select(booking => new BookingDto
            {
                Id = booking.Id,
                MovieTitle = booking.Showtime?.Movie?.Title ?? "N/A",
                RoomName = booking.Showtime?.Room?.Name ?? "N/A",
                StartTime = booking.Showtime?.StartTime ?? DateTime.Now,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt,
                PaymentMethod = booking.PaymentMethod,


                Tickets = booking.Tickets?.Select(t => new TicketDto
                {
                    Id = t.Id,
                    SeatName = $"{t.Seat.Row}{t.Seat.Number}",
                    SeatType = t.Seat.SeatType,
                    Price = t.Price,
                    Status = t.Status
                }).ToList() ?? new List<TicketDto>()
            });
        }

        private string GenerateBookingCode()
        {
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var randomPart = new Random().Next(100000, 999999).ToString();
            return $"PEN-{datePart}-{randomPart}";
        }

        public async Task<IEnumerable<BookingDto>> GetByUserAsync(string userId)
        {
            var bookings = await _context.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.Showtime).ThenInclude(s => s.Movie)
                .Include(b => b.Showtime)
                    .ThenInclude(s => s.Room)
                        .ThenInclude(r => r.CinemaBranch)
                .Include(b => b.Showtime).ThenInclude(s => s.Room)
                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return bookings.Select(booking => new BookingDto
            {
                Id = booking.Id,
                MovieTitle = booking.Showtime?.Movie?.Title ?? "N/A",
                PosterUrl = booking.Showtime?.Movie?.PosterUrl ?? "",
                BookingCode = booking.BookingCode,
                RoomName = booking.Showtime?.Room?.Name ?? "N/A",
                CinemaName = booking.Showtime?.Room?.CinemaBranch?.Name ?? "N/A",
                CinemaAddress = booking.Showtime?.Room?.CinemaBranch?.Address ?? "N/A",
                StartTime = booking.Showtime?.StartTime ?? DateTime.Now,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt,
                PaymentMethod = booking.PaymentMethod,

                Tickets = booking.Tickets.Select(t => new TicketDto
                {
                    Id = t.Id,
                    SeatName = $"{t.Seat.Row}{t.Seat.Number}",
                    SeatType = t.Seat.SeatType,
                    Price = t.Price,
                    Status = t.Status
                }).ToList()
            });
        }
        public async Task<BookingDto?> GetByBookingCodeAsync(string bookingCode)
        {
            var booking = await _context.Bookings
                .Include(b => b.Showtime).ThenInclude(s => s.Movie)
                .Include(b => b.Showtime).ThenInclude(s => s.Room)
                .ThenInclude(r => r.CinemaBranch)
                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);

            if (booking == null) return null;

            return new BookingDto
            {
                Id = booking.Id,
                BookingCode = booking.BookingCode,
                MovieTitle = booking.Showtime?.Movie?.Title ?? "N/A",
                CinemaName = booking.Showtime?.Room?.CinemaBranch?.Name ?? "N/A",
                RoomName = booking.Showtime?.Room?.Name ?? "N/A",
                StartTime = booking.Showtime?.StartTime ?? DateTime.Now,
                TotalAmount = booking.TotalAmount,
                Status = booking.Status,
                Tickets = booking.Tickets.Select(t => new TicketDto
                {
                    Id = t.Id,
                    SeatName = $"{t.Seat.Row}{t.Seat.Number}",
                    SeatType = t.Seat.SeatType,
                    Price = t.Price
                }).ToList()
            };
        }

        public async Task<object> GetTicketCheckStatusAsync(string bookingCode)
        {
            var booking = await _context.Bookings
        .Include(b => b.Showtime)
            .ThenInclude(s => s.Movie)
        .Include(b => b.Showtime)
            .ThenInclude(s => s.Room)
                .ThenInclude(r => r.CinemaBranch)
        .Include(b => b.Tickets)
            .ThenInclude(t => t.Seat) 
        .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);

            if (booking == null)
                return new { valid = false, status = "invalid", message = "Mã vé không hợp lệ" };

            if (booking.Status != "Paid")
                return new { valid = false, status = "unpaid", message = "Vé chưa thanh toán" };

            if (booking.Showtime == null)
                return new { valid = false, status = "error", message = "Thiếu dữ liệu suất chiếu" };

            var now = DateTime.Now;
            var showtime = booking.Showtime.StartTime;

            if (booking.IsCheckedIn)
            {
                return new
                {
                    valid = true,
                    canCheckIn = false,
                    status = "used",
                    message = "Vé đã được sử dụng",
                    checkInTime = booking.CheckedInAt
                };
            }

            if (now > showtime.AddMinutes(30))
            {
                return new
                {
                    valid = false,
                    canCheckIn = false,
                    status = "expired",
                    message = "Vé đã hết hạn (quá 30p từ khi phim bắt đầu)"
                };
            }
            if (booking == null) return new { valid = false, message = "Mã vé không tồn tại" };

            return new
            {
                valid = true,
                canCheckIn = !booking.IsCheckedIn,
                status = booking.IsCheckedIn ? "used" : "ready",
                message = booking.IsCheckedIn ? "Vé đã được sử dụng" : "Vé hợp lệ",
                data = new
                {
                    bookingCode = booking.BookingCode,
                    movieTitle = booking.Showtime?.Movie?.Title,
                    cinemaName = booking.Showtime?.Room?.CinemaBranch?.Name,
                    roomName = booking.Showtime?.Room?.Name,

                    seats = booking.Tickets?
                .Select(t => $"{t.Seat?.Row}{t.Seat?.Number}")
                .ToList(),

                    startTime = booking.Showtime?.StartTime.ToString("dd/MM/yyyy HH:mm"),
                    totalAmount = booking.TotalAmount,
                    checkInTime = booking.CheckedInAt
                }
            };
        }   

        public async Task<(bool Success, string Message)> CheckInByCodeAsync(string bookingCode)
        {
            var booking = await _context.Bookings
                .Include(b => b.Showtime)
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);

            if (booking == null)
                return (false, "Mã vé không tồn tại");

            if (booking.Status != "Paid")
                return (false, "Vé chưa thanh toán");

            if (booking.IsCheckedIn)
                return (false, "Vé đã được sử dụng trước đó");

            booking.IsCheckedIn = true;
            booking.CheckedInAt = DateTime.Now;

            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();

            return (true, "Check-in thành công");
        }
    }
}