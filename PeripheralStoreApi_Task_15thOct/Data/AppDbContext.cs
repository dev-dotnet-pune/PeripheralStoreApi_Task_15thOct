using Microsoft.EntityFrameworkCore;
using PeripheralStoreApi.Models;

namespace PeripheralStoreApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Peripheral> Peripheral { get; set; }

        // Optional: configure defaults with Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Peripheral>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}
