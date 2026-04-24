namespace neneticket_backend.Models
{
    public class Account
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        public ICollection<AccountRole>? AccountRoles { get; set; }

        public virtual ICollection<Booking>? Bookings { get; set; } = new List<Booking>();
    }
}