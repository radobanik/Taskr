using System.ComponentModel.DataAnnotations;

namespace Taskr.Domain.Entities;

public class Comment : BaseEntity
{
    public Comment()
    {
    }
    
    [Required]
    public Guid TaskId { get; set; }
    
    [Required]
    public Guid AuthorId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Content { get; set; } = string.Empty;
    
    public TaskItem Task { get; set; } = null!;
    public User Author { get; set; } = null!;
}