public class CreateBookingDto
{
    public int ShowtimeId { get; set; }
    public List<int> SeatIds { get; set; } = new();

    public string PaymentMethod { get; set; }
}