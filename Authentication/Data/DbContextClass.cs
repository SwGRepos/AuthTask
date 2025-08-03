using Authentication.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Data
{
    public class DbContextClass : DbContext
    {
        protected readonly IConfiguration Configuration;
        public DbContextClass(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
        }
        public DbSet<UserDetails> UserDetails { get; set; }
        public DbSet<Roles> Roles { get; set; }
    }
}
