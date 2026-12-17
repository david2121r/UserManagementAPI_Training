using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        public User? GetById(List<User> users, int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public int GetCount(List<User> users)
        {
            return users.Count;
        }
    }
}
