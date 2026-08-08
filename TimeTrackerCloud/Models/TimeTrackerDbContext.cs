using Microsoft.EntityFrameworkCore;

namespace TimeTrackerCloud.Models
{
    public class TimeTrackerDbContext : DbContext
    {
        public TimeTrackerDbContext(DbContextOptions<TimeTrackerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Session> Sessions { get; set; }
        public DbSet<App> Apps { get; set; }
        public DbSet<TrackedProcess> Processes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<IgnoredProcess> IgnoredProcesses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // To ensure compatibility with our existing SQL Schema
            modelBuilder.Entity<Session>()
                .Property(s => s.DurationInSeconds)
                .HasComputedColumnSql("DATEDIFF(SECOND, StartTimeUTC, EndTimeUTC)");
        }
    }
}
