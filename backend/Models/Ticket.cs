using neneticket_backend.Models;

public class Ticket : BaseEntity
{
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    public int ShowtimeId { get; set; }
    public Showtime? Showtime { get; set; }

    public int SeatId { get; set; }
    public Seat? Seat { get; set; }

    public decimal Price { get; set; }
    public string Status { get; set; } = "Holding";
    public DateTime HoldExpiredAt { get; set; }
}