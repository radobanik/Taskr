using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;

namespace Taskr.Application.Queries.Tasks.GetTaskByUser;

public class GetTasksByUserQuery : PaginatedRequest, IRequest<PaginatedResponse<TaskSummaryDto>>
{
    public Guid UserId { get; set; }
}