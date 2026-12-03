using LernWebBro.UsersDTO;
using Microsoft.EntityFrameworkCore;

namespace LernWebBro
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
    }
}
