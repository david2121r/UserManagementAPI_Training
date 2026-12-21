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
    }
}
