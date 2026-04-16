using Microsoft.EntityFrameworkCore;
using WedHenho.Models;
namespace WedHenho.Data   
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}