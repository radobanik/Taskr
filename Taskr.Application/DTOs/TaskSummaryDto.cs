namespace Taskr.Application.DTOs;

public class TaskSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public int AssigneeCount { get; set; }
    public int CommentCount { get; set; }
}