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
        public DbSet<SessionToken> SessionTokens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Configure UserTrail (join table)
            modelBuilder.Entity<UserTrail>()
                .HasKey(ut => new { ut.UserID, ut.TrailID });

            modelBuilder.Entity<UserTrail>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTrails)
                .HasForeignKey(ut => ut.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserTrail>()
                .HasOne(ut => ut.Trail)
                .WithMany(t => t.UserTrails)
                .HasForeignKey(ut => ut.TrailID)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure TrailSegment
            modelBuilder.Entity<TrailSegment>()
                .HasKey(t => new { t.TrailID, t.SegmentID });

            modelBuilder.Entity<TrailSegment>()
                .Property(t => t.SegmentID)
                .HasComputedColumnSql("nextval('get_segment_id')");

            modelBuilder.Entity<TrailSegment>()
                .HasOne(t => t.Trail)
                .WithMany(t => t.Segments)
                .HasForeignKey(t => t.TrailID)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure UserPoint
            modelBuilder.Entity<UserPoint>()
                .HasKey(p => new { p.UserID, p.PointID });

            modelBuilder.Entity<UserPoint>()
                .Property(p => p.PointID)
                .HasComputedColumnSql("nextval('get_user_point_id')");

            modelBuilder.Entity<UserPoint>()
                .HasOne(p => p.User)
                .WithMany(u => u.Points)
                .HasForeignKey(p => p.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SessionToken>();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.LogTo(Console.WriteLine);
        }

    }
}