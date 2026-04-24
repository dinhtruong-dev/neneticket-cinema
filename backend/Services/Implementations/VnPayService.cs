using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using neneticket_backend.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace neneticket_backend.Services.Implementations
{
    public class VnPayService : IVnPayService // Nếu bác có interface IVnPayService thì giữ nguyên nhé
    {
        private readonly IConfiguration _config;
        private readonly ILogger<VnPayService> _logger;

        public VnPayService(IConfiguration config, ILogger<VnPayService> logger)
        {
            _config = config;
            _logger = logger;
        }
        
        public string CreatePaymentUrl(Booking booking, string ipAddress)
        {
            var vnpay = new VnPayLibrary();

            string baseUrl = _config["VnPay:BaseUrl"];
            string returnUrl = _config["VnPay:ReturnUrl"];
            string tmnCode = _config["VnPay:TmnCode"];
            string hashSecret = _config["VnPay:HashSecret"];

            var now = DateTime.Now;
            var expire = now.AddMinutes(15);

            vnpay.AddRequestData("vnp_Version", "2.1.0");
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", tmnCode);
            vnpay.AddRequestData("vnp_Amount", ((long)(booking.TotalAmount * 100)).ToString());
            vnpay.AddRequestData("vnp_CreateDate", now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_ExpireDate", expire.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", ipAddress);
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang {booking.Id}");
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);
            vnpay.AddRequestData("vnp_TxnRef", booking.Id.ToString());

            var url = vnpay.CreateRequestUrl(baseUrl, hashSecret);

            _logger.LogInformation("===== VNPAY CREATE LOG =====");
            _logger.LogInformation("BookingId: {BookingId}", booking.Id);
            _logger.LogInformation("Amount: {Amount}", booking.TotalAmount);
            _logger.LogInformation("DATA TO HASH: {Raw}", vnpay.LastRawData);
            _logger.LogInformation("HASH: {Hash}", vnpay.LastSecureHash);
            _logger.LogInformation("FINAL URL: {Url}", url);

            return url;
        }

        // ================= VALIDATE SIGNATURE =================
        public bool ValidateSignature(IQueryCollection collections)
        {
            var vnpay = new VnPayLibrary();

            _logger.LogInformation("===== VNPAY VALIDATE LOG =====");

            foreach (var (key, value) in collections)
            {
                if (key.StartsWith("vnp_"))
                {
                    // Lấy thẳng string từ ASP.NET Core, KHÔNG tự decode thêm lần nào nữa
                    vnpay.AddResponseData(key, value.ToString());
                    _logger.LogInformation("PARAM: {Key} = {Value}", key, value.ToString());
                }
            }

            string hashSecret = _config["VnPay:HashSecret"];
            string inputHash = collections["vnp_SecureHash"].FirstOrDefault();

            _logger.LogInformation("INPUT HASH: {InputHash}", inputHash);

            bool isValid = vnpay.ValidateSignature(inputHash, hashSecret);

            _logger.LogInformation("DATA TO HASH: {Raw}", vnpay.LastRawData);
            _logger.LogInformation("MY HASH: {MyHash}", vnpay.LastSecureHash);
            _logger.LogInformation("SIGNATURE VALID: {Valid}", isValid);

            return isValid;
        }
    }
}