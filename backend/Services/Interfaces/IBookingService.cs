using neneticket_backend.DTO.Bookings;
using neneticket_backend.Models;

public interface IBookingService
{
    Task<Booking?> GetByIdAsync(int id);
    Task<Booking> CreateAsync(CreateBookingDto dto, string userId);
    Task<bool> ConfirmPaymentAsync(int bookingId, string transactionNo);
    Task<bool> CancelPaymentAsync(int bookingId);
    Task CleanupExpiredBookingsAsync();
    Task<BookingDto> GetBookingDetailsAsync(int bookingId, string userId);
    Task<IEnumerable<BookingDto>> GetAllAsync();
    Task<IEnumerable<BookingDto>> GetByUserAsync(string userId);
    Task<BookingDto?> GetByBookingCodeAsync(string bookingCode);
    Task<(bool Success, string Message)> CheckInByCodeAsync(string bookingCode);
    Task<object> GetTicketCheckStatusAsync(string bookingCode);
}
