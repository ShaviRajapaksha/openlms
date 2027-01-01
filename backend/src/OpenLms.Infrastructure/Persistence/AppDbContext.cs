using Microsoft.EntityFrameworkCore;
using OpenLms.Application.Interfaces;
using OpenLms.Domain.Entities;

namespace OpenLms.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IAppDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<SiteSettings> SiteSettings => Set<SiteSettings>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(256);
            e.HasIndex(x => x.Email).IsUnique();
        });

        builder.Entity<Course>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200);
            e.HasOne(x => x.Instructor)
             .WithMany()
             .HasForeignKey(x => x.InstructorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Lesson>().Property(x => x.Title).HasMaxLength(200);

        builder.Entity<Enrollment>()
            .HasIndex(x => new { x.StudentId, x.CourseId })
            .IsUnique();
    }
}