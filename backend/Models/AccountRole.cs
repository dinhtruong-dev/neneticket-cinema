namespace neneticket_backend.Models
{
    public class AccountRole
    {
        public string AccountId { get; set; }
        public Account Account { get; set; }
        public string RoleId { get; set; }
        public Role Role { get; set; }
    }
}
