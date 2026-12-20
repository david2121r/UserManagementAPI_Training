using UserManagementAPI.Models;

namespace UserManagementAPI.Storage
{
    public class UserStore
    {
        private readonly List<User> _users = new();
        private readonly object _lock = new();
        internal readonly object users;
        private int _nextId = 1;

        public bool TryAdd(User user) {
            lock (_lock) {
                bool exists = _users.Any(u => u.Name == user.Name || u.Email == user.Email);

                if (exists)
                {
                    return false;
                }

                user.Id = _nextId++;
                _users.Add(user);

                return true;
            }
        }

        public User? FindById(int id)
        {
            lock (_lock)
            {
                return _users.FirstOrDefault(u => u.Id == id);
            }
        }

        public User? FindByName(string name) {
            lock (_lock) { 
                return _users.FirstOrDefault(u => u.Name == name);
            }
        }

        public IReadOnlyList<User> GetAll() { 
            lock (_lock) { 
                return _users.ToList();
            }
        }

        public bool Remove(User user) {
            lock (_lock) {
                return _users.Remove(user);
            }
        }
    }
}
