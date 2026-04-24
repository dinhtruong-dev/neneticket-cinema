namespace neneticket_backend.DTO.Ticket
{
    public class TicketDto
    {
        public int Id { get; set; }
        public string SeatName { get; set; } 
        public string SeatType { get; set; } 
        public decimal Price { get; set; }
        public string Status { get; set; }
    }
}
