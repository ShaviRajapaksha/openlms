using OpenLms.Domain.Common;

namespace OpenLms.Domain.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsPublished { get; set; }
    public Guid InstructorId { get; set; }
    public User? Instructor { get; set; }
    public List<Lesson> Lessons { get; set; } = [];
}