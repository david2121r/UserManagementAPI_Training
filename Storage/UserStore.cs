using UserManagementAPI.Models;

namespace UserManagementAPI.Storage
{
    public class UserStore
    {
        public List<User> Users { get; } = new();
    }
}
