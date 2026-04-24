using System.ComponentModel.DataAnnotations.Schema;

namespace neneticket_backend.Models
{
    public class PaymentTransaction : BaseEntity
    {
        public int BookingId { get; set; }
        public virtual Booking? Booking { get; set; }

        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual Account? User { get; set; }

        public string? ExternalTransactionId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public string PaymentMethod { get; set; } = "VNPay";
        public string? Message { get; set; }
    }
}