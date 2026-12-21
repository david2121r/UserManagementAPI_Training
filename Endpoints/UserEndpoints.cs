using System.Runtime.CompilerServices;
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

                return HttpResults.Ok(result.Data);
            });
        }
    }
}
