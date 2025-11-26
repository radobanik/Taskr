using MediatR;

namespace Taskr.Application.Commands.Tasks.DeleteTask;

public class DeleteTaskCommand : IRequest<Unit>
{
    public Guid TaskId { get; set; }
}