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

        public int GetCount(List<User> users)
        {
            return _store.Users.Count;
        }
    }
}
