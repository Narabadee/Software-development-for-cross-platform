using ProductApi.Data;
using ProductApi.Models;

namespace ProductApi.Services
{
    public class USERSDbService : IUserService
    {
        private readonly USERSDbContext _context;

        public USERSDbService(USERSDbContext context)
        {
            _context = context;
        }

        public IEnumerable<USERS> GetAll()
        {
            return _context.Users.ToList();
        }
        public USERS? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.user_id == id);
        }

        public USERS Create(USERS user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public bool Update(int id, USERS user)
        {
            var existing = _context.Users.FirstOrDefault(u => u.user_id == id);
            if (existing is null) return false;

            existing.username= user.username;
            existing.role = user.role;
            existing.full_name = user.full_name;
            existing.email = user.email;
            existing.phone = user.phone;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _context.Users.FirstOrDefault(u => u.user_id == id);
            if (existing is null) return false;

            _context.Users.Remove(existing);
            _context.SaveChanges();
            return true;
        }
    } 
}