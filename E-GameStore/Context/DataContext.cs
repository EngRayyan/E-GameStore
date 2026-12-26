using BCryptNet;
using E_GameStore.Models;
using Microsoft.EntityFrameworkCore;

namespace E_GameStore.Context
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Models.Game>().HasKey(g => g.QRCode);
            
            modelBuilder.Entity<LookUp>().HasData(
                new LookUp { Id = 1, majorId=0,minorId=1,name="Catagory" },
                new LookUp { Id = 2, majorId=0,minorId=2,name="RPG"},
                new LookUp { Id = 3, majorId=0,minorId=3,name="Story mode"},
                new LookUp { Id = 4, majorId=0,minorId=4,name="Online mode"},
                new LookUp { Id = 5, majorId=0,minorId=5,name="Racing"},
                new LookUp { Id = 6, majorId=0,minorId=6,name="Sport"}
            );
            //string hashedPassword = BCrypt.HashPassword("admin123")="$2a$11$XpugpmCN8ps/NdVOSquAd.x1fiwUkfea6StbXY7f2ly8PLn2RRGte";
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, username = "admin", email = "admin@example.com", hashedPassword = "$2a$11$XpugpmCN8ps/NdVOSquAd.x1fiwUkfea6StbXY7f2ly8PLn2RRGte", isAdmin = true }
                );
            modelBuilder.Entity<User>().HasIndex(u => u.username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.email).IsUnique();

        }
        // Tables
        public DbSet<Models.User> Users { get; set; }
        public DbSet<Models.Game> Games { get; set; }
        public DbSet<Models.LookUp> LookUps { get; set; }
    }
}
