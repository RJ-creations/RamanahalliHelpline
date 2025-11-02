using Microsoft.EntityFrameworkCore;
using Ramanahalli.Models;

namespace Ramanahalli.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DeviceToken> DeviceTokens { get; set; } = null!;
        public DbSet<Alert> Alerts { get; set; } = null!;

        // This ensures a default SQLite connection if not configured via DI
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var dbPath = System.IO.Path.Combine(basePath, "rama.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

    }
}
