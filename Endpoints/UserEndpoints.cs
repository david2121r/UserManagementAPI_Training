using System.Runtime.CompilerServices;
using UserManagementAPI.Enums;
using UserManagementAPI.Interfaces;
using UserManagementAPI.Services;
using UserManagementAPI.Storage;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace UserManagementAPI.Endpoints
{
    public static class UserEndpoints
    {
        public static void MapUserEndpoints(this RouteGroupBuilder group) {
            group.MapGet("/", (IUserService Service) =>
            {
                var result = Service.GetAllUsers();

                return result.Status switch
                {
                    ServiceStatus.Success => HttpResults.Ok(result.Data),
                    _ => HttpResults.StatusCode(500)
                };
            });
            group.MapGet("/{id}", (int id, IUserService Service) =>
            {
                var result = Service.GetById(id);

                return result.Status switch
                {
                    ServiceStatus.Success => HttpResults.Ok(result.Data),
                    ServiceStatus.NotFound => HttpResults.NotFound(new {error = result.Error}),
                    _ => HttpResults.StatusCode(500)
                };
            });

            group.MapGet("/{name}", (string name, IUserService Service) =>
            {
                var result = Service.GetByName(name);

                return result.Status switch
                {
                    ServiceStatus.Success => HttpResults.Ok(result.Data),
                    ServiceStatus.NotFound => HttpResults.NotFound(new { error = result.Error }),
                    ServiceStatus.InvalidData => HttpResults.BadRequest(new { error = result.Error }),
                    _ => HttpResults.StatusCode(500)
                };
            });
        }
    }
}
