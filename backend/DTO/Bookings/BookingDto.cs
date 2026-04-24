using neneticket_backend.DTO.Ticket;

namespace neneticket_backend.DTO.Bookings
{
    public class BookingDto
    {
        public int Id { get; set; }
        public string MovieTitle { get; set; }
        public string RoomName { get; set; }
        public DateTime StartTime { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingCode { get; set; } = string.Empty;
        public string PosterUrl { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string PaymentMethod { get; set; }
        public List<TicketDto> Tickets { get; set; } = new();
        public string CinemaName { get; set; }
        public string CinemaAddress { get; set; }
        public bool IsCheckedIn { get; set; }
        public DateTime? CheckedInAt { get; set; }
    }
}
