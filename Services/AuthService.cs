using Microsoft.AspNetCore.Identity;
using UserManagementAPI.DTOs.Requests;
using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Enums;
using UserManagementAPI.Interfaces;
using UserManagementAPI.Mappings;
using UserManagementAPI.Models;
using UserManagementAPI.Results;
using UserManagementAPI.Storage;
using UserManagementAPI.Validators;

namespace UserManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserStore _store;
        private readonly UserValidator _validator;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(UserStore store, UserValidator validator, IPasswordHasher<User> passwordHasher) {
            _store = store;
            _validator = validator;
            _passwordHasher = passwordHasher;
        }

        public ServiceResult<UserResponse> Register(RegisterRequest request) {
            if (!_validator.IsValidName(request.Name)) {
                return new ServiceResult<UserResponse>(ServiceStatus.InvalidData, error: "Invalid username", data: null);
            }

            if (!_validator.IsValidEmail(request.Email)) {
                return new ServiceResult<UserResponse>(ServiceStatus.InvalidData, error: "Invalid email", data: null);
            }

            if (!_validator.IsValidPassword(request.Password))
            {
                return new ServiceResult<UserResponse>(ServiceStatus.InvalidData, error: "Invalid password", data: null);
            }

            User newUser = new User { Name = request.Name, Email = request.Email, CreatedAt = DateTime.UtcNow, isBanned = false, BannedAt = null, Role = Role.User };

            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, request.Password);

            if (!_store.TryAdd(newUser)) {
                return new ServiceResult<UserResponse>(ServiceStatus.Conflict, error: "Username or email already exists", data: null);
            }

            return new ServiceResult<UserResponse>(ServiceStatus.Success, UserMapper.ToResponse(newUser));
        }

        public ServiceResult<UserResponse> Login(LoginRequest request) {
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Password)) {
                return new ServiceResult<UserResponse>(ServiceStatus.InvalidData, null, "Invalid data");
            }

            var user = _store.FindByName(request.Name);

            if (user == null)
            {
                return new ServiceResult<UserResponse>(ServiceStatus.Unauthorized, null, "Invalid credentials");
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed) {
                return new ServiceResult<UserResponse>(ServiceStatus.Unauthorized, null, "Invalid credentials");
            }

            if (user.isBanned) {
                return new ServiceResult<UserResponse>(ServiceStatus.Forbidden, null, "Account banned");
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded) {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            }

            return new ServiceResult<UserResponse>(ServiceStatus.Success, UserMapper.ToResponse(user));
        }

        public ServiceStatus ChangePassword(int id, ChangePasswordRequest request) {
            var user = _store.FindById(id);

            if (user == null) {
                return ServiceStatus.NotFound;
            }

            if (string.IsNullOrWhiteSpace(request.oldPassword) || string.IsNullOrWhiteSpace(request.newPassword)) {
                return ServiceStatus.InvalidData;
            }

            if (!_validator.IsValidPassword(request.newPassword))
            {
                return ServiceStatus.InvalidData;
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.oldPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                return ServiceStatus.Unauthorized;
            }

            if (request.oldPassword == request.newPassword) {
                return ServiceStatus.InvalidData;
            }

            if (user.isBanned)
            {
                return ServiceStatus.Forbidden;
            }

            user.PasswordHash = _passwordHasher.HashPassword(user, request.newPassword);

            return ServiceStatus.Success;
        }
    }
}
