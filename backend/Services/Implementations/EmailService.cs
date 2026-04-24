using neneticket_backend.Services.Interfaces;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System.Threading.Tasks;

namespace neneticket_backend.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendBookingConfirmation(
            string toEmail,
            string fullName,
            string bookingId,
            string movieName,
            string seats,
            string totalPrice)
        {
            var email = new MimeMessage();

            // ✅ FIX: dùng Email thay vì Sender
            var senderEmail = _config["EmailSettings:Email"];

            email.From.Add(new MailboxAddress("PENGU IMAX", senderEmail));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = $"[PENGU IMAX] XÁC NHẬN ĐẶT VÉ - #{bookingId}";

            var builder = new BodyBuilder
            {
                HtmlBody = $@"
                <div style='font-family: Arial; max-width:600px; padding:20px; background:#1a1a2e; color:#fff;'>
                    <h2 style='color:#00f2ea;'>Chúc mừng {fullName}!</h2>
                    <p>Bạn đã đặt vé thành công tại <b>PENGU IMAX</b></p>
                    <hr/>
                    <p><b>Mã vé:</b> <span style='color:#ff4d4f'>{bookingId}</span></p>
                    <p><b>Phim:</b> {movieName}</p>
                    <p><b>Ghế:</b> {seats}</p>
                    <p><b>Tổng tiền:</b> {totalPrice} VNĐ</p>
                    <hr/>
                    <p>Chúc bạn xem phim vui vẻ 🎬</p>
                </div>"
            };

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

                // ✅ FIX: dùng Email + Password đúng key
                await smtp.AuthenticateAsync(
                    _config["EmailSettings:Email"],
                    _config["EmailSettings:Password"]
                );

                await smtp.SendAsync(email);
            }
            catch (Exception ex)
            {
                // log rõ lỗi thật
                Console.WriteLine("❌ EMAIL ERROR: " + ex.Message);
                throw;
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }
}