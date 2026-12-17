using UserManagementAPI.Models;
using UserManagementAPI.Storage;

namespace UserManagementAPI.Services
{
    public class AuthService
    {
        private readonly UserStore _store;

        public AuthService(UserStore store) { 
            _store = store;
        }

        public void register(User user)
        {
            _store.Users.Add(user);
        }
    }
}
