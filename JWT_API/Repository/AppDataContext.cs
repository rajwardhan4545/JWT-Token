using JWT_API.Models;
using Microsoft.EntityFrameworkCore;

namespace JWT_API.Repository
{
    public class AppDataContext:DbContext
    {
        public AppDataContext(DbContextOptions<AppDataContext> options) : base(options) { 
        
        }

        public DbSet<Employee>Employee { get; set; }

        public DbSet<Department>Department { get; set; }

        public DbSet<UserInfo>UserInfo { get; set; }
    }
}
