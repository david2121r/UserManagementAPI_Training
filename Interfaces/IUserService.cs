using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Enums;
using UserManagementAPI.Results;

namespace UserManagementAPI.Interfaces
{
    public interface IUserService
    {
        ServiceResult<List<UserResponse>> GetAllUsers();
        ServiceResult<UserResponse> GetById(int id);
        ServiceResult<UserResponse> GetByName(string name);
        ServiceStatus Delete(int id);
    }
}
