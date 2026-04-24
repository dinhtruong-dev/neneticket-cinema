namespace neneticket_backend.DTO.CinemasBrand
{
    public class CreateCinemaBranchDto
    {
        public int CinemaId { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
    }
}
