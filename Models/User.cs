using UserManagementAPI.Enums;

namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? BannedAt { get; set; }
        public bool isBanned { get; set; }
        public Role Role { get; set; }
    }
}
