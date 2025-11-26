using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using TaskStatus = Taskr.Domain.Enums.TaskStatus;

namespace Taskr.Application.Queries.Tasks.GetTaskByStatus;

public class GetTasksByStatusQuery : PaginatedRequest, IRequest<PaginatedResponse<TaskSummaryDto>>
{
    public TaskStatus Status { get; set; }
}