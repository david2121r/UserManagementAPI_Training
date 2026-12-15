using UserManagementAPI.Enums;

namespace UserManagementAPI.DTOs.Responses
{
    public class UserSearchResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public Role Role { get; set; }
    }
}
