using neneticket_backend.Models;
using Microsoft.AspNetCore.Http;

namespace neneticket_backend.Services
{
    public interface IVnPayService
    {
        string CreatePaymentUrl(Booking booking, string ipAddress);
        bool ValidateSignature(IQueryCollection collections);
    }
}