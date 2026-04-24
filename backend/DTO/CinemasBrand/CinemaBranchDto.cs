namespace neneticket_backend.DTO.CinemasBrand
{
    public class CinemaBranchDto
    {
        public int Id { get; set; }
        public int CinemaId { get; set; }
        public string CinemaName { get; set; } = "";

        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";

        public bool IsActive { get; set; }
    }
}
