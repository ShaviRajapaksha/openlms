using OpenLms.Domain.Common;

namespace OpenLms.Domain.Entities;

public enum UserRole { Student, Instructor, Admin }

public class User : BaseEntity
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Student;
}