using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;

namespace Taskr.Application.Queries.Tasks.GetAllTasks;

public class GetAllTasksQuery : PaginatedRequest, IRequest<PaginatedResponse<TaskSummaryDto>>
{
}