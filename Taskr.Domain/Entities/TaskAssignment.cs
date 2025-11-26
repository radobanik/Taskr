using System.ComponentModel.DataAnnotations;

namespace Taskr.Domain.Entities;

public class TaskAssignment : BaseEntity
{
    public TaskAssignment()
    {
    }
    
    [Required]
    public Guid TaskId { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UnassignedAt { get; set; }

    public TaskItem Task { get; set; } = null!;
    public User User { get; set; } = null!;

    public bool IsActive => UnassignedAt == null;
}