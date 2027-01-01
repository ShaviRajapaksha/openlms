using Microsoft.EntityFrameworkCore;
using OpenLms.Domain.Entities;

namespace OpenLms.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Course> Courses { get; }
    DbSet<Lesson> Lessons { get; }
    DbSet<Enrollment> Enrollments { get; }
    DbSet<SiteSettings> SiteSettings { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}