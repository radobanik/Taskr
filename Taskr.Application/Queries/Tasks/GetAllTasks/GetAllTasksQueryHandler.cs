using Mapster;
using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Queries.Tasks.GetAllTasks;

public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, PaginatedResponse<TaskSummaryDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetAllTasksQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<PaginatedResponse<TaskSummaryDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var paginatedTasks = await _taskRepository.GetAllPaginatedAsync(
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