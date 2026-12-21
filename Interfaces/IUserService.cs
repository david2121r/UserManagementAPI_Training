using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Results;

namespace UserManagementAPI.Interfaces
{
    public interface IUserService
    {
        ServiceResult<List<UserResponse>> GetAllUsers();
    }
}
