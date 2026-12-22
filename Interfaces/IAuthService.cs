using UserManagementAPI.DTOs.Requests;
using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Enums;
using UserManagementAPI.Results;

namespace UserManagementAPI.Interfaces
{
    public interface IAuthService
    {
        ServiceResult<UserResponse> Register(RegisterRequest request);
        ServiceResult<UserResponse> Login(LoginRequest request);
        ServiceStatus ChangePassword(int id, ChangePasswordRequest request);
    }
}
