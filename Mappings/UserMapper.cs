using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Models;

namespace UserManagementAPI.Mappings
{
    public class UserMapper
    {
        public static UserResponse ToResponse(User user) { 
            return new UserResponse 
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                IsBanned = user.isBanned,
                BannedAt = user.BannedAt,
                Role = user.Role
            };
        }
        }
    }
}
