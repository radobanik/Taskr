using MediatR;
using Taskr.Application.DTOs;

namespace Taskr.Application.Queries.Tasks.GetTaskById;

public class GetTaskByIdQuery : IRequest<TaskDto>
{
    public Guid TaskId { get; set; }
}