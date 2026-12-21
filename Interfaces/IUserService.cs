using UserManagementAPI.DTOs.Responses;

namespace UserManagementAPI.Interfaces
{
    public interface IUserService
    {
        List<UserResponse> GetAll();
    }
}
