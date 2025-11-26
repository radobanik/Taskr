using System.ComponentModel.DataAnnotations;
using Taskr.Domain.Enums;
using TaskStatus = Taskr.Domain.Enums.TaskStatus;

namespace Taskr.Domain.Entities;

public class TaskItem : BaseEntity
{
    public TaskItem()
    {
    }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDate { get; set; }

    [Required]
    public Guid CreatedById { get; set; }

    public User CreatedBy { get; set; } = null!;

    public ICollection<TaskAssignment> Assignments { get; private set; } = new List<TaskAssignment>();
    public ICollection<Comment> Comments { get; private set; } = new List<Comment>();
}