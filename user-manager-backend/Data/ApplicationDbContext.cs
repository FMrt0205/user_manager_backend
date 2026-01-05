using Microsoft.EntityFrameworkCore;
using user_manager_backend.Models;

namespace user_manager_backend.Data
{
    public class ApplicationDbContext : DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
        {
        }


        public DbSet<User> Users { get; set; }

      
    }
}
