using Microsoft.AspNetCore.Identity.Data;
using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Results;

namespace UserManagementAPI.Interfaces
{
    public interface IAuthService
    {
        ServiceResult<UserResponse> Register(RegisterRequest request);
    }
}
