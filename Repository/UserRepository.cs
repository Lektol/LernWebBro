using LernWebBro.UsersDTO;
using Microsoft.EntityFrameworkCore;

namespace LernWebBro.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _db.Users.AsNoTracking().ToListAsync();
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _db.Users.FindAsync(id);
        }

        public async Task<bool> IsEmailAvailable(string email)
        {
            List<User> list = await GetAllAsync();
            User? user = list.FirstOrDefault(user => user.Email == email);
            return user == null;
        }

        public async Task AddAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(User user)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
