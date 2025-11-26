using MediatR;
using Taskr.Application.DTOs;
using Taskr.Domain.Enums;

namespace Taskr.Application.Commands.Tasks.CreateTask;

public class CreateTaskCommand : IRequest<TaskDto>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
}