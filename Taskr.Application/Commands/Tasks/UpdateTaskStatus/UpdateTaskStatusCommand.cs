using System.Text.Json.Serialization;
using MediatR;
using Taskr.Application.DTOs;
using TaskStatus = Taskr.Domain.Enums.TaskStatus;

namespace Taskr.Application.Commands.Tasks.UpdateTaskStatus;

public class UpdateTaskStatusCommand : IRequest<TaskSummaryDto>
{
    [JsonIgnore]
    public Guid TaskId { get; set; }
    public TaskStatus Status { get; set; }
}