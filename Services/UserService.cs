using UserManagementAPI.Models;
using UserManagementAPI.Storage;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        private readonly UserStore _store;

        public UserService(UserStore store)
        {
            _store = store;
        }
    }
}
