namespace neneticket_backend.DTO.Cinemas;
public class CinemaDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<CinemaBranchDto> Branches { get; set; } = new();
}