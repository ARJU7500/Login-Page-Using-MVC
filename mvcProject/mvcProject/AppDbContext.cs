using Microsoft.EntityFrameworkCore;
using mvcProject.Models;

namespace mvcProject
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<UserMaster> UserMaster { get; set; }
    }
}
