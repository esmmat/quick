using Microsoft.EntityFrameworkCore;
using QuickZeit.Core.Models;

namespace QuickZeit.Core.Data
{
    public class QuickZeitDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<TimeEntry> TimeEntries { get; set; }
        public DbSet<UserSettings> UserSettings { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<UserProject> UserProjects { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Using SQLite. Will be changed to SQL Server later on.
            optionsBuilder.UseSqlite("Data Source=D:\\Databases\\TimeTracker.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TimeEntry>()
                .HasOne(te => te.User)
                .WithMany(u => u.TimeEntries)
                .HasForeignKey(te => te.UserId)
                .IsRequired();

            // One-to-one: User has one UserSettings.
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserSettings)
                .WithOne(us => us.User)
                .HasForeignKey<UserSettings>(us => us.UserId);

            modelBuilder.Entity<UserSettings>()
                .Property(us => us.WeeklyWorkingHours)
                .HasDefaultValue(40.0);

            modelBuilder.Entity<UserSettings>()
                .Property(us => us.DailyWorkingHours)
                .HasDefaultValue(8.0);

            modelBuilder.Entity<UserSettings>()
                .Property(us => us.AnnualVacationDays)
                .HasDefaultValue(20);

            modelBuilder.Entity<UserSettings>()
                .Property(us => us.RemainingVacationDays)
                .HasDefaultValue(0);

            modelBuilder.Entity<UserSettings>()
                .Property(us => us.WorkingDays)
                .HasDefaultValue("[]");

            // Self-referencing one-to-many:
            modelBuilder.Entity<User>()
                .HasOne(u => u.Creator)
                .WithMany(u => u.CreatedUsers)
                .HasForeignKey(u => u.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // One-to-many: Project has many TimeEntries.
            modelBuilder.Entity<TimeEntry>()
                .HasOne(te => te.Project)
                .WithMany(p => p.TimeEntries)
                .HasForeignKey(te => te.ProjectId)
                .IsRequired();

            // Many-to-many: Users and Projects via UserProject.
            modelBuilder.Entity<UserProject>()
                .HasKey(up => new { up.UserId, up.ProjectId });

            modelBuilder.Entity<UserProject>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserProjects)
                .HasForeignKey(up => up.UserId);

            modelBuilder.Entity<UserProject>()
                .HasOne(up => up.Project)
                .WithMany(p => p.UserProjects)
                .HasForeignKey(up => up.ProjectId);

            modelBuilder.Entity<Project>()
                .Property(p => p.Status)
                .HasDefaultValue("InProgress"); // Default value

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Project)
                .WithMany() 
                .HasForeignKey(n => n.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
