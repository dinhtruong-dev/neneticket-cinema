namespace neneticket_backend.DTO.Seats
{
    public class SeatStatusDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Type { get; set; } 
        public decimal Price { get; set; }
        public bool IsBooked { get; set; } 
    }
}
