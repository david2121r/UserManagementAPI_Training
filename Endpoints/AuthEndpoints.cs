using System.Diagnostics.CodeAnalysis;
using UserManagementAPI.DTOs.Requests;
using UserManagementAPI.Enums;
using UserManagementAPI.Interfaces;

using HttpResults = Microsoft.AspNetCore.Http.Results;


namespace UserManagementAPI.Endpoints
{
    public class AuthEndpoints
    {
        public static void MapAuthEndpoints(this RouteGroupBuilder group) { 
            group.MapPost("/register"), (RegisterRequest request, IAuthService authService) =>
            {
                var result = authService.Register(request);

                return result.Status switch
                {
                    ServiceStatus.Success
                        when result.Data is not null => HttpResults.Created($"/users/{result.Data.Id}", result.Data),

                    ServiceStatus.InvalidData => HttpResults.BadRequest(new(error = result.Error)),

                    ServiceStatus.Conflict => HttpResults.Conflict(new(error = result.Error)),

                    _ => HttpResults.StatusCode(500)
                };
            });
        }
    }
}
