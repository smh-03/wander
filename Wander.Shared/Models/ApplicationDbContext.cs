using Microsoft.EntityFrameworkCore;

namespace Wander.Shared.Models
{
    /*****************************
     *provides the interface for 
     *communicating with the client
     ****************************/
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Trail> Trails { get; set; } = null!;
        public DbSet<UserTrail> UserTrails { get; set; } = null!;
        public DbSet<TrailSegment> TrailSegments { get; set; } = null!;
        public DbSet<UserPoint> UserPoints { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
            .HasIndex(u => u._Email)
            .IsUnique();

            // Configure UserTrail (join table)
            modelBuilder.Entity<UserTrail>()
                .HasKey(ut => new { ut._UserID, ut._TrailID });

            modelBuilder.Entity<UserTrail>()
                .HasOne(ut => ut._User)
                .WithMany(u => u.UserTrails)
                .HasForeignKey(ut => ut._UserID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserTrail>()
                .HasOne(ut => ut._Trail)
                .WithMany(t => t.UserTrails)
                .HasForeignKey(ut => ut._TrailID)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure TrailSegment
            modelBuilder.Entity<TrailSegment>()
                .HasKey(t => new { t._TrailID, t._SegmentID });

            modelBuilder.Entity<TrailSegment>()
                .Property(t => t._SegmentID)
                .HasComputedColumnSql("nextval('get_segment_id')");

            modelBuilder.Entity<TrailSegment>()
                .HasOne(t => t._Trail)
                .WithMany(t => t.Segments)
                .HasForeignKey(t => t._TrailID)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure UserPoint
            modelBuilder.Entity<UserPoint>()
                .HasKey(p => new { p._UserID, p._PointID });

            modelBuilder.Entity<UserPoint>()
                .Property(p => p._PointID)
                .HasComputedColumnSql("nextval('get_user_point_id')");

            modelBuilder.Entity<UserPoint>()
                .HasOne(p => p.User)
                .WithMany(u => u.Points)
                .HasForeignKey(p => p._UserID)
                .OnDelete(DeleteBehavior.Cascade);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.LogTo(Console.WriteLine);
        }

    }
}