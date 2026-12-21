using Microsoft.AspNetCore.Identity;
using UserManagementAPI.Endpoints;
using UserManagementAPI.Interfaces;
using UserManagementAPI.Models;
using UserManagementAPI.Services;
using UserManagementAPI.Storage;
using UserManagementAPI.Validators;

var builder = WebApplication.CreateBuilder(args);

var store = new UserStore();

builder.Services.AddSingleton(store);
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserValidator>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();


var usersGroup = app.MapGroup("/users");

usersGroup.MapAuthEndpoints();
usersGroup.MapUserEndpoints();




app.Run();