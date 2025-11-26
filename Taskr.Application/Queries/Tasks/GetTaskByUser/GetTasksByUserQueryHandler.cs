using Mapster;
using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Queries.Tasks.GetTaskByUser;

public class GetTasksByUserQueryHandler : IRequestHandler<GetTasksByUserQuery, PaginatedResponse<TaskSummaryDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetTasksByUserQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<PaginatedResponse<TaskSummaryDto>> Handle(GetTasksByUserQuery request, CancellationToken cancellationToken)
    {
        var paginatedTasks = await _taskRepository.GetByAssigneePaginatedAsync(
            request.UserId,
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