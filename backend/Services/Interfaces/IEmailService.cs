namespace neneticket_backend.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendBookingConfirmation(
            string toEmail,
            string fullName,
            string bookingId,
            string movieName,
            string seats,
            string totalPrice);
    }
}