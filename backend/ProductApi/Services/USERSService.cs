using ProductApi.Models;

namespace ProductApi.Services
{
    public interface IUserService
    {
        IEnumerable<USERS> GetAll();
        USERS? GetById(int user_id);
        USERS Create(USERS user);
        bool Update(int user_id, USERS user);
        bool Delete(int user_id);
    }
    public class USERSService : IUserService
    {
        private readonly List<USERS> _users = new() {

        };

        private int _nextId = 4;

        public IEnumerable<USERS> GetAll() => _users;
        public USERS? GetById(int id) => _users.FirstOrDefault(u => u.user_id == id);

        public USERS Create(USERS users)
        {
            users.user_id = _nextId++;
            _users.Add(users);
            return users;
        }

        public bool Update(int id, USERS users)
        {
            var existing = GetById(id);
            if (existing is null) return false;

            existing.username = users.username;
            existing.role = users.role;
            existing.full_name = users.full_name;
            existing.email = users.email;
            existing.phone = users.phone;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing is null) return false;
            _users.Remove(existing);
            return true;
        }
    }
}
