using Microsoft.AspNetCore.Identity;
using UserManagementAPI.DTOs.Requests;
using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Enums;
using UserManagementAPI.Models;
using UserManagementAPI.Services;
using UserManagementAPI.Storage;

List<User> user_list = new List<User>();
int nextId = 1;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var passwordHasher = new PasswordHasher<User>();

UserStore store = new UserStore();
AuthService authService = new AuthService(store);
UserService userService = new UserService(store);

bool isValidPassord(string? password) 
{
    if (string.IsNullOrWhiteSpace(password)) 
    {
        return false;
    }

    if (password.Length < 8 || password.Length > 128)
    {
        return false;
    }

    return true;
}

app.MapPost("/users/register", (RegisterRequest request) =>
{
    bool exists = user_list.Any(u => u.Name == request.Name || u.Email == request.Email);

    if (exists)
    {
        return Results.Conflict();
    }

    if (string.IsNullOrWhiteSpace(request.Name)) 
    { 
        return Results.BadRequest();
    }

    if (request.Name.Length < 3 || request.Name.Length > 24) { 
        return Results.BadRequest();
    }

    if (!isValidPassord(request.Password)) 
    {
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
        CreatedAt = DateTime.UtcNow,
        isBanned = false,
        Role = Role.User
    };

    newuser.PasswordHash = passwordHasher.HashPassword(newuser, request.Password);

    user_list.Add(newuser);
    return Results.Created();
});

app.MapPost("/users/login", (LoginRequest request) =>
{
    if(string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest();
    }

    var foundUser = user_list.FirstOrDefault(u => u.Name == request.Name);

    if (foundUser == null)
    {
        return Results.Unauthorized();
    }

    var result = passwordHasher.VerifyHashedPassword(foundUser, foundUser.PasswordHash, request.Password);

    if (result == PasswordVerificationResult.Failed)
    {
        return Results.Unauthorized();
    }

    if (foundUser.isBanned == true) 
    {
        return Results.StatusCode(403);
    }

    if(result == PasswordVerificationResult.SuccessRehashNeeded)
    {
        foundUser.PasswordHash = passwordHasher.HashPassword(foundUser, request.Password);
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

app.MapGet("/users", () =>
{
    if (user_list == null) {
        return Results.NotFound();
    }

    var response = user_list.Select(u => new UserResponse{Id = u.Id, Name = u.Name,Email = u.Email, Role = u.Role, IsBanned = u.isBanned, CreatedAt = u.CreatedAt, BannedAt = u.BannedAt}).ToList();

    return Results.Ok(response);
});

app.MapGet("/users/count", () =>
{
    int count = userService.GetCount(user_list);
    return Results.Ok(count);
});

app.MapGet("/users/{id}", (int id) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (foundUser == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(new UserResponse
    {
        Id = foundUser.Id,
        Name = foundUser.Name,
        Email = foundUser.Email,
        Role = foundUser.Role,
        IsBanned = foundUser.isBanned,
        CreatedAt = foundUser.CreatedAt,
        BannedAt = foundUser.BannedAt
    });
});


app.MapDelete("/users/{id}", (int id) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (foundUser == null)
    {
        return Results.NotFound();
    }

    user_list.Remove(foundUser);
    return Results.StatusCode(204);
});

app.MapPatch("/users/{id}/name", (int id, ChangeNameRequest request) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest();
    }

    if (foundUser == null)
    {
        return Results.NotFound();
    }

    if (request.Name.Length < 3 || request.Name.Length > 24)
    {
        return Results.BadRequest();
    }

    bool exists = user_list.Any(u => u.Name == request.Name && u.Id != id);

    if (exists) {
        return Results.Conflict();
    }
    
    foundUser.Name = request.Name;
    return Results.Ok();
});

app.MapPatch("/users/{id}/email", (int id, ChangeEmailRequest request) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (foundUser == null)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@') || !request.Email.Contains('.') || request.Email.Contains(' '))
    {
        return Results.BadRequest();
    }

    bool exists = user_list.Any(u => u.Email == request.Email && u.Id != id);
    if (exists)
    {
        return Results.Conflict();
    }

    foundUser.Email = request.Email;
    return Results.Ok();
});

app.MapPatch("/users/{id}/password", (int id, ChangePasswordRequest request) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (foundUser == null)
    {
        return Results.NotFound();
    }

    if (!isValidPassord(request.newPassword))
    {
        return Results.BadRequest();
    }

    if (!isValidPassord(request.oldPassword))
    {
        return Results.BadRequest();
    }

    var result = passwordHasher.VerifyHashedPassword(foundUser, foundUser.PasswordHash, request.oldPassword);

    if (result == PasswordVerificationResult.Failed)
    {
        return Results.Unauthorized();
    }

    if (request.newPassword == request.oldPassword)
    {
        return Results.BadRequest();
    }

    foundUser.PasswordHash = passwordHasher.HashPassword(foundUser, request.newPassword);
    return Results.Ok();
});

app.MapPatch("/users/{id}/role", (int id, ChangeRoleRequest request) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (foundUser == null)
    {
        return Results.NotFound();
    }

    if (!Enum.IsDefined(request.role)) {
        return Results.BadRequest();
    }

    foundUser.Role = request.role;
    return Results.Ok();
});

app.MapPatch("/users/{id}/ban", (int id) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (foundUser == null) 
    { 
        return Results.NotFound();
    }

    if(foundUser.isBanned)
    {
        return Results.StatusCode(409);
    }

    foundUser.isBanned = true;
    foundUser.BannedAt = DateTime.UtcNow;
    return Results.Ok();
});

app.MapPatch("/users/{id}/unban", (int id) =>
{
    var foundUser = user_list.FirstOrDefault(u => u.Id == id);

    if (foundUser == null)
    {
        return Results.NotFound();
    }

    if (!foundUser.isBanned)
    {
        return Results.StatusCode(409);
    }

    foundUser.isBanned = false;
    foundUser.BannedAt = null;
    return Results.Ok();
});

app.MapGet("/users/search", (string? name) =>
{
    if (string.IsNullOrWhiteSpace(name)) {
        return Results.BadRequest();
    }

    var foundUsers = user_list.Where(u => u.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).Select(u => new UserSearchResponse{Id = u.Id, Name = u.Name, Email = u.Email, Role = u.Role}).ToList();

    return Results.Ok(foundUsers);
});

app.MapGet("/users/filters", (Role? role, bool? isBanned) =>
{
    if (role.HasValue && !Enum.IsDefined(role.Value)) 
    {
        return Results.BadRequest();
    }

    IEnumerable<User> filteredUsers = user_list;

    if (role.HasValue) { 
        filteredUsers = filteredUsers.Where(u => u.Role == role.Value);
    }

    if (isBanned.HasValue) {
        filteredUsers = filteredUsers.Where(u => u.isBanned == isBanned.Value);
    }

    var result = filteredUsers.Select(u => new UserResponse { Id = u.Id, Name = u.Name, Email = u.Email, Role = u.Role });

    return Results.Ok(result);
});

app.MapGet("/users/sort", (int page = 1, int pagesize = 10, string sortBy = "id", bool descending = false) => 
{
    if (page < 1 || pagesize < 1 || pagesize > 100)
    {
        return Results.BadRequest();
    }

    IEnumerable<User> users = user_list;

    switch (sortBy) 
    {
        case "id":
            if (descending)
                users = users.OrderByDescending(u => u.Id);
            else
                users = users.OrderBy(u => u.Id);
            break;
        case "name":
            if (descending)
                users = users.OrderByDescending(u => u.Name);
            else
                users = users.OrderBy(u => u.Name);
            break;
        case "createdAt":
            if (descending)
                users = users.OrderByDescending(u => u.CreatedAt);
            else
                users = users.OrderBy(u => u.CreatedAt);
            break;

        default:
            return Results.BadRequest();
    }

    int totalUsers = user_list.Count;
    int totalPages = (int)Math.Ceiling((double)totalUsers / pagesize);

    int skip = page > totalPages ? totalUsers : (page - 1) * pagesize;

    users = users.Skip(skip).Take(pagesize);

    var result = users.Select(u => new UserResponse{Id = u.Id,Name = u.Name,Email = u.Email,Role = u.Role,IsBanned = u.isBanned,CreatedAt = u.CreatedAt,BannedAt = u.BannedAt}).ToList();

    return Results.Ok(new PagedUsersResponse { Page = page, PageSize = pagesize, TotalPages = totalPages, TotalUsers = totalUsers, Users = result });
});

app.MapGet("/users/statistics", () => 
{
    int totalUsers = user_list.Count;
    int BannedUsers = user_list.Count(u => u.isBanned);
    int UnbannedUsers = user_list.Count(u => !u.isBanned);
    int Admins = user_list.Count(u => u.Role == Role.Admin);
    int Moderators = user_list.Count(u => u.Role == Role.Moderator);
    int Users = user_list.Count(u => u.Role == Role.User); 
    int RegisteredLast24Hours = user_list.Count(u => u.CreatedAt > DateTime.UtcNow.AddHours(-24));
    int RegisteredLast7Days = user_list.Count(u => u.CreatedAt > DateTime.UtcNow.AddDays(-7));
    
    return Results.Ok(new StatisticsResponse
    {
        TotalUsers = totalUsers,
        BannedUsers = BannedUsers,
        UnbannedUsers = UnbannedUsers,
        Admins = Admins,
        Moderators = Moderators,
        Users = Users,
        RegisteredLast24Hours = RegisteredLast24Hours,
        RegisteredLast7Days = RegisteredLast7Days
    });
});

app.Run();
