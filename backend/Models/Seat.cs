using neneticket_backend.Models;

public class Seat : BaseEntity
{
    public int RoomId { get; set; }
    public Room? Room { get; set; }

    public string Row { get; set; } = string.Empty;
    public int Number { get; set; }

    public string SeatType { get; set; } = "Normal";
}