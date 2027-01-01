using System.ComponentModel.DataAnnotations;

namespace OpenLms.Application.Courses;

public record CourseRequest(
    [Required, MaxLength(200)] string Title,
    [Required, MaxLength(2000)] string Description,
    bool IsPublished);

public record LessonRequest(
    [Required, MaxLength(200)] string Title,
    [Required, MaxLength(20000)] string Content,
    [Range(1, 1000)] int Order);

public record CourseSummary(
    Guid Id, string Title, string Description, string Instructor, bool IsPublished);

public record LessonDto(Guid Id, string Title, int Order, string? Content);

public record CourseDetail(
    Guid Id, string Title, string Description, string Instructor,
    bool IsPublished, List<LessonDto> Lessons);