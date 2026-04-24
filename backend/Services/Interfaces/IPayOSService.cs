using neneticket_backend.Models;

namespace neneticket_backend.Services.Interfaces
{
    public interface IPayOSService
    {
        Task<string> CreatePaymentUrl(Booking booking);
    }
}