using System.Text.Json.Serialization;
using MediatR;
using Taskr.Application.DTOs;
using Taskr.Domain.Enums;

namespace Taskr.Application.Commands.Tasks.UpdateTask;

public class UpdateTaskCommand : IRequest<TaskSummaryDto>
{
    [JsonIgnore]
    public Guid TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
}