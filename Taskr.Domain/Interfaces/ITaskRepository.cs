using Taskr.Domain.Entities;
using Taskr.Domain.Enums;
using TaskStatus = Taskr.Domain.Enums.TaskStatus;

namespace Taskr.Domain.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TaskItem> GetByCommentIdAsync(Guid commentId, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetByPriorityAsync(TaskPriority priority, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetByAssigneeAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskItem>> GetByCreatorAsync(Guid userId, CancellationToken cancellationToken = default);
    
    Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetAllPaginatedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByStatusPaginatedAsync(TaskStatus status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByPriorityPaginatedAsync(TaskPriority priority, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByAssigneePaginatedAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByCreatorPaginatedAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    
    Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<TaskAssignment?> GetAssignmentAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default);
    Task AddAssignmentAsync(TaskAssignment assignment, CancellationToken cancellationToken = default);
}