using System.ComponentModel.DataAnnotations.Schema; // Cần thêm cái này để dùng [ForeignKey]

namespace neneticket_backend.Models
{
    public class Booking : BaseEntity
    {
        public string? UserId { get; set; } 

        [ForeignKey("UserId")]
        public virtual Account? User { get; set; }

        public int ShowtimeId { get; set; }
        public virtual Showtime? Showtime { get; set; }

        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string PaymentMethod { get; set; } = "Cash";
        public string BookingCode { get; set; } = string.Empty;
        public bool IsCheckedIn { get; set; } = false;
        public DateTime? CheckedInAt { get; set; }
        public virtual ICollection<Ticket>? Tickets { get; set; } = new List<Ticket>();
    }
}