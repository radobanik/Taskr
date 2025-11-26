using System.Text.Json.Serialization;
using MediatR;
using Taskr.Application.DTOs;

namespace Taskr.Application.Commands.Tasks.AssignTask;

public class AssignTaskCommand : IRequest<TaskDto>
{
    [JsonIgnore]
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
}