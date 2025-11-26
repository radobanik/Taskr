namespace Taskr.Application.DTOs;

public class TaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public string Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public UserDto CreatedBy { get; set; }
    public List<UserDto> Assignees { get; set; }
    public List<CommentDto> Comments { get; set; }
}