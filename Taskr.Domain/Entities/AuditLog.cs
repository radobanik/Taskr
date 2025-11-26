using System.ComponentModel.DataAnnotations;

namespace Taskr.Domain.Entities;

public class AuditLog
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    [Required]
    [MaxLength(100)]
    public string EntityName { get; set; } = string.Empty;
    
    [Required]
    public Guid EntityId { get; set; }
    
    [Required]
    [MaxLength(20)]
    public string Action { get; set; } = string.Empty;
    
    public Guid? UserId { get; set; }
    
    [MaxLength(100)]
    public string? UserName { get; set; }
    
    [MaxLength(100)]
    public string? PropertyName { get; set; }
    
    [MaxLength(500)]
    public string? OldValue { get; set; }
    
    [MaxLength(500)]
    public string? NewValue { get; set; }
    
    [MaxLength(200)]
    public string? TableName { get; set; }
}