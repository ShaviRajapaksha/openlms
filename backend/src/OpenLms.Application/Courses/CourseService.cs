using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenLms.Application.Common;
using OpenLms.Application.Interfaces;
using OpenLms.Domain.Entities;

namespace OpenLms.Application.Courses;

public class CourseService(IAppDbContext db)
{
    private static readonly Expression<Func<Course, CourseSummary>> ToSummary =
        c => new CourseSummary(
            c.Id, c.Title, c.Description, c.Instructor!.FullName, c.IsPublished);

    public Task<List<CourseSummary>> GetPublishedAsync() =>
        db.Courses.Where(c => c.IsPublished)
            .OrderByDescending(c => c.CreatedAt)
            .Select(ToSummary)
            .ToListAsync();

    public Task<List<CourseSummary>> GetManagedAsync(CurrentUser user) =>
        db.Courses.Where(c => user.IsAdmin || c.InstructorId == user.Id)
            .OrderByDescending(c => c.CreatedAt)
            .Select(ToSummary)
            .ToListAsync();

    public async Task<CourseDetail?> GetByIdAsync(Guid id, CurrentUser user)
    {
        var course = await db.Courses.AsNoTracking()
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return null;

        var canManage = user.IsAdmin || course.InstructorId == user.Id;
        if (!course.IsPublished && !canManage) return null;

        var canRead = canManage || await db.Enrollments
            .AnyAsync(e => e.CourseId == id && e.StudentId == user.Id);

        var lessons = course.Lessons
            .OrderBy(l => l.Order)
            .Select(l => new LessonDto(l.Id, l.Title, l.Order, canRead ? l.Content : null))
            .ToList();

        return new CourseDetail(course.Id, course.Title, course.Description,
            course.Instructor!.FullName, course.IsPublished, lessons);
    }

    public async Task<Guid> CreateAsync(CourseRequest request, CurrentUser user)
    {
        var course = new Course { InstructorId = user.Id };
        Apply(course, request);
        db.Courses.Add(course);
        await db.SaveChangesAsync();
        return course.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, CourseRequest request, CurrentUser user)
    {
        var course = await FindManagedAsync(id, user);
        if (course is null) return false;

        Apply(course, request);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CurrentUser user)
    {
        var course = await FindManagedAsync(id, user);
        if (course is null) return false;

        db.Courses.Remove(course);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Guid?> AddLessonAsync(Guid courseId, LessonRequest request, CurrentUser user)
    {
        if (await FindManagedAsync(courseId, user) is null) return null;

        var lesson = new Lesson { CourseId = courseId };
        Apply(lesson, request);
        db.Lessons.Add(lesson);
        await db.SaveChangesAsync();
        return lesson.Id;
    }

    public async Task<bool> UpdateLessonAsync(
        Guid courseId, Guid lessonId, LessonRequest request, CurrentUser user)
    {
        var lesson = await FindManagedLessonAsync(courseId, lessonId, user);
        if (lesson is null) return false;

        Apply(lesson, request);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteLessonAsync(Guid courseId, Guid lessonId, CurrentUser user)
    {
        var lesson = await FindManagedLessonAsync(courseId, lessonId, user);
        if (lesson is null) return false;

        db.Lessons.Remove(lesson);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EnrollAsync(Guid courseId, CurrentUser user)
    {
        if (!await db.Courses.AnyAsync(c => c.Id == courseId && c.IsPublished))
            return false;

        if (await db.Enrollments.AnyAsync(e => e.CourseId == courseId && e.StudentId == user.Id))
            return true;

        db.Enrollments.Add(new Enrollment { CourseId = courseId, StudentId = user.Id });
        await db.SaveChangesAsync();
        return true;
    }

    private Task<Course?> FindManagedAsync(Guid id, CurrentUser user) =>
        db.Courses.FirstOrDefaultAsync(
            c => c.Id == id && (user.IsAdmin || c.InstructorId == user.Id));

    private async Task<Lesson?> FindManagedLessonAsync(
        Guid courseId, Guid lessonId, CurrentUser user)
    {
        if (await FindManagedAsync(courseId, user) is null) return null;

        return await db.Lessons.FirstOrDefaultAsync(
            l => l.Id == lessonId && l.CourseId == courseId);
    }

    private static void Apply(Course course, CourseRequest request)
    {
        course.Title = request.Title.Trim();
        course.Description = request.Description.Trim();
        course.IsPublished = request.IsPublished;
    }

    private static void Apply(Lesson lesson, LessonRequest request)
    {
        lesson.Title = request.Title.Trim();
        lesson.Content = request.Content;
        lesson.Order = request.Order;
    }
}