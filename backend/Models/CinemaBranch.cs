using neneticket_backend.Models;

public class CinemaBranch : BaseEntity
{
    public int CinemaId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public Cinema? Cinema { get; set; }
    public ICollection<Room>? Rooms { get; set; }
}