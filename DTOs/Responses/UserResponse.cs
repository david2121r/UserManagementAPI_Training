using UserManagementAPI.Enums;

namespace UserManagementAPI.DTOs.Responses
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsBanned { get; set; }
        public Role Role { get; set; }
        public DateTime? BannedAt { get; set; }
    }
}
