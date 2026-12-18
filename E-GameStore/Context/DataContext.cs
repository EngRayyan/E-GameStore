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
        }
        // Tables
        public DbSet<Models.User> Users { get; set; }
        public DbSet<Models.Game> Games { get; set; }
        public DbSet<Models.LookUp> LookUps { get; set; }
    }
}
