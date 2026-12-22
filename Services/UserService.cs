using UserManagementAPI.DTOs.Responses;
using UserManagementAPI.Enums;
using UserManagementAPI.Interfaces;
using UserManagementAPI.Mappings;
using UserManagementAPI.Models;
using UserManagementAPI.Results;
using UserManagementAPI.Storage;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly UserStore _store;

        public UserService(UserStore store)
        {
            _store = store;
        }

        public ServiceResult<List<UserResponse>> GetAllUsers() {
            var users = _store.GetAll();

            var responseList = users.Select(UserMapper.ToResponse).ToList();

            return new ServiceResult<List<UserResponse>> (ServiceStatus.Success, responseList);
        }

        public ServiceResult<UserResponse> GetById(int id) {
            var user = _store.FindById(id);

            if (user == null) {
                return new ServiceResult<UserResponse>(ServiceStatus.NotFound, error: "user dont found", data: null);
            }

            return new ServiceResult<UserResponse>(ServiceStatus.Success, UserMapper.ToResponse(user));
        }

        public ServiceResult<UserResponse> GetByName(string name) {
            if (string.IsNullOrWhiteSpace(name) == true) {
                return new ServiceResult<UserResponse>(ServiceStatus.InvalidData, error: "Invalid name", data: null);
            }

            var user = _store.FindByName(name);

            if (user == null) {
                return new ServiceResult<UserResponse>(ServiceStatus.NotFound, error: "user dont found", data: null);
            }

            return new ServiceResult<UserResponse>(ServiceStatus.Success, UserMapper.ToResponse(user));
        }

        public ServiceStatus Delete(int id) {
            var user = _store.FindById(id);

            if (user == null)
            {
                return ServiceStatus.NotFound;
            }

            _store.Remove(user);
            return ServiceStatus.Success;
        }
    }
}
