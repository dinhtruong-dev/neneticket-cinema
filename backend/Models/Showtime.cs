namespace neneticket_backend.Models
{
    public class Showtime : BaseEntity
    {
        public int MovieId { get; set; }
        public virtual Movie? Movie { get; set; }

        public int RoomId { get; set; }
        public virtual Room? Room { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public decimal BasePrice { get; set; }

        public virtual ICollection<Booking>? Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Ticket>? Tickets { get; set; } 
    }
}