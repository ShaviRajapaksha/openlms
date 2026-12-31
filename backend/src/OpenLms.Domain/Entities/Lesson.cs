using OpenLms.Domain.Common;

namespace OpenLms.Domain.Entities;

public class Lesson : BaseEntity
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public int Order { get; set; }
}