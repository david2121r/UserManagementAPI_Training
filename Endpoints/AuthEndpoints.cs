using UserManagementAPI.DTOs.Requests;
using UserManagementAPI.Enums;
using UserManagementAPI.Interfaces;

using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace UserManagementAPI.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this RouteGroupBuilder group)
        {
            group.MapPost("/register", (RegisterRequest request,IAuthService authService) =>
            {
                var result = authService.Register(request);

                return result.Status switch
                {
                    ServiceStatus.Success when result.Data is not null => HttpResults.Created($"/users/{result.Data.Id}",result.Data),

                    ServiceStatus.InvalidData => HttpResults.BadRequest(new { error = result.Error }),

                    ServiceStatus.Conflict => HttpResults.Conflict(new { error = result.Error }),

                    _ => HttpResults.StatusCode(500)
                };
            });

            group.MapPost("/login", (LoginRequest request, IAuthService authService) =>
            {
                var result = authService.Login(request);

                return result.Status switch
                {
                    ServiceStatus.Success => HttpResults.Ok(result.Data),

                    ServiceStatus.InvalidData => HttpResults.BadRequest(new { error = result.Error }),

                    ServiceStatus.Unauthorized => HttpResults.Unauthorized(),

                    ServiceStatus.Forbidden => HttpResults.StatusCode(403),

                    _ => HttpResults.StatusCode(500)
                };
            });

            group.MapPatch("/{id}/password", (int id, IAuthService authService, ChangePasswordRequest request) =>
            {
                var result = authService.ChangePassword(id, request);

                return result.Status switch
                {
                    ServiceStatus.Success => HttpResults.Ok(),

                    ServiceStatus.InvalidData => HttpResults.BadRequest(),

                    ServiceStatus.Unauthorized => HttpResults.Unauthorized(),

                    ServiceStatus.Forbidden => HttpResults.StatusCode(403),

                    _ => HttpResults.StatusCode(500)
                };
            });
        }
    }
}