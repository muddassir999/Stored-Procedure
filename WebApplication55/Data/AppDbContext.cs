using Microsoft.EntityFrameworkCore;
using WebApplication55.dto;
using WebApplication55.model;
namespace WebApplication55.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }

        public DbSet<cart> Cart { get; set; }

        public DbSet<cartitem> CartItem { get; set; }
        public DbSet<order> order { get; set; }

        public DbSet<orderItem> orderItem { get; set; }

    }
   
}
