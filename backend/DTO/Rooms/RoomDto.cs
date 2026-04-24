namespace neneticket_backend.DTO.Rooms
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int CinemaBranchId { get; set; }
        public string CinemaName { get; set; } = "";
        public string BranchName { get; set; } = "";

        public bool IsActive { get; set; }
        public int TotalSeats { get; set; }
    }
}
