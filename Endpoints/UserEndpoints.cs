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
            group.MapGet("/GetById/{id}", (int id, IUserService Service) =>
            {
                var result = Service.GetById(id);

                return result.Status switch
                {
                    ServiceStatus.Success => HttpResults.Ok(result.Data),
                    ServiceStatus.NotFound => HttpResults.NotFound(new {error = result.Error}),
                    _ => HttpResults.StatusCode(500)
                };
            });

            group.MapGet("/GetByName/{name}", (string name, IUserService Service) =>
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

            group.MapPost("/Delete/{id}", (int id, IUserService Service) =>
            {
                var result = Service.Delete(id);

                return result.Status switch
                {
                    ServiceStatus.Success => HttpResults.StatusCode(204),
                    ServiceStatus.NotFound => HttpResults.NotFound(),
                    _ => HttpResults.StatusCode(500)
                };
            });
        }
    }
}
