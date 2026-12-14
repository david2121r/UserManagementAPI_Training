using System.Xml.Linq;
using UserManagementAPI.DTOs.Requests;
using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Enums;
using UserManagementAPI.Models;

List<User> user_list = new List<User>();
int nextId = 1;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/users/register", (RegisterRequest request) =>
{
    bool exists = user_list.Any(u => u.Name == request.Name && u.Email == request.Email);

    if (exists)
    {
        return Results.Conflict();
    }

    if (request.Name.Length < 3 || request.Name.Length > 24) { 
        return Results.BadRequest();
    }

    if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@') || !request.Email.Contains('.') || request.Email.Contains(' ')) { 
        return Results.BadRequest();
    }

    User newuser = new User
    {
        Id = nextId++,
        Name = request.Name,
        Email = request.Email,
        Password = request.Password,
        CreatedAt = DateTime.Now,
        isBanned = false,
        Role = Role.User
    };

    user_list.Add(newuser);
    return Results.Created();
});

app.MapPost("/users/login", (LoginRequest request) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Name == request.Name && u.Password == request.Password);

    if (foundUser == null)
    {
        return Results.Unauthorized();
    }

    if (foundUser.isBanned == true) 
    {
        return Results.StatusCode(403);
    }

    UserResponse response_for_user = new UserResponse
    {
        Id = foundUser.Id,
        Name = foundUser.Name,
        Email = foundUser.Email,
        CreatedAt = foundUser.CreatedAt,
        IsBanned = foundUser.isBanned,
        Role = foundUser.Role
    };

    return Results.Ok(response_for_user);
});

app.Run();
