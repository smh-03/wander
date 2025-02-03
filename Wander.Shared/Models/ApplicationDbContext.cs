using Microsoft.EntityFrameworkCore;

namespace Wander.Shared.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Way> Ways { get; set; }
        public DbSet<Waypoint> Points { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Waypoint>()
                .HasKey(w => w._id);

            modelBuilder.Entity<Waypoint>()
                .Property(w => w._id)
                .HasColumnName("point_id")
                .ValueGeneratedOnAdd();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.LogTo(Console.WriteLine);
        }

    }
}