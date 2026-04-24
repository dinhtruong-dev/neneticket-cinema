using neneticket_backend.Models;

public class Room : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int CinemaBranchId { get; set; }
    public virtual CinemaBranch? CinemaBranch { get; set; }

    public virtual ICollection<Seat>? Seats { get; set; } = new List<Seat>();
    public virtual ICollection<Showtime>? Showtimes { get; set; } = new List<Showtime>();
}