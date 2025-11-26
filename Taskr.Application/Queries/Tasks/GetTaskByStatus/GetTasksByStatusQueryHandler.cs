using Mapster;
using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Queries.Tasks.GetTaskByStatus;

public class GetTasksByStatusQueryHandler : IRequestHandler<GetTasksByStatusQuery, PaginatedResponse<TaskSummaryDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetTasksByStatusQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<PaginatedResponse<TaskSummaryDto>> Handle(GetTasksByStatusQuery request, CancellationToken cancellationToken)
    {
        var paginatedTasks = await _taskRepository.GetByStatusPaginatedAsync(
            request.Status,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var dtos = paginatedTasks.TaskItems.Adapt<List<TaskSummaryDto>>();

        return new PaginatedResponse<TaskSummaryDto>(
            dtos,
            paginatedTasks.TotalCount,
            request.PageNumber,
            request.PageSize);
    }
}