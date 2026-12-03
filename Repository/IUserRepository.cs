using LernWebBro.UsersDTO;

namespace LernWebBro.Repository
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();

        Task<User?> GetByIdAsync(string id);

        Task AddAsync(User user);

        Task DeleteAsync(User user);
        Task<bool> IsEmailAvailable(string email);

        Task SaveChangesAsync();
    }
}
