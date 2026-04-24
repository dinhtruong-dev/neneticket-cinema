using neneticket_backend.Models;

public class Cinema : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<CinemaBranch>? Branches { get; set; }
}