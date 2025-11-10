using KasaHubBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace KasaHubBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<UserProgress> UserProgress { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Language> Languages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Language>().HasData(
                new Language { Id = 1, Code = "twi", Name = "Twi" },
                new Language { Id = 2, Code = "ewe", Name = "Ewe" },
                new Language { Id = 3, Code = "ga", Name = "Ga" },
                new Language { Id = 4, Code = "dagbani", Name = "Dagbani" }
            );
        }
    }
}
