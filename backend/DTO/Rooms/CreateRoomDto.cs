namespace neneticket_backend.DTO.Rooms
{
    public class CreateRoomDto
    {
        public string Name { get; set; } = string.Empty;
        public int CinemaId { get; set; }
        public int CinemaBranchId { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; } 
    }
}
