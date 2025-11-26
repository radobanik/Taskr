using System.ComponentModel.DataAnnotations;
using Taskr.Domain.Enums;

namespace Taskr.Domain.Entities;

public class User : BaseEntity
{
    public User()
    {
    }
    
    [EmailAddress]
    [MaxLength(50)]
    public string Email { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string PasswordHash { get; set; } = null!;
    
    [MinLength(1)]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [MinLength(1)]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;
    public ICollection<TaskItem> CreatedTasks { get; set; } = new List<TaskItem>();
    public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
