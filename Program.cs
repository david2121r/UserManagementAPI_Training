using UserManagementAPI.DTOs.Requests;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/users/register", () =>
{
    
});

app.Run();
