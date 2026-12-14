using UserManagementAPI.DTOs.Requests;
using UserManagementAPI.Models;
using UserManagementAPI.Enums;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/users/register", (RegisterRequest request) =>
{
    
});

app.Run();
