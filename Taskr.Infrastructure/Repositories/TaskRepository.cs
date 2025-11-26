using Microsoft.EntityFrameworkCore;
using Taskr.Application.Common;
using Taskr.Domain.Entities;
using Taskr.Domain.Interfaces;
using Taskr.Infrastructure.Data;
using TaskStatus = Taskr.Domain.Enums.TaskStatus;
using TaskPriority = Taskr.Domain.Enums.TaskPriority;

namespace Taskr.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskManagerDbContext _context;

    public TaskRepository(TaskManagerDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments)
            .ThenInclude(a => a.User)
            .Include(t => t.Comments)
            .ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<TaskItem> GetByCommentIdAsync(Guid commentId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments)
            .Include(t => t.Comments)
            .FirstAsync(t => t.Comments.Any(a => a.Id == commentId), cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.Status == status)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetByPriorityAsync(TaskPriority priority, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.Priority == priority)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetByAssigneeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.Assignments.Any(a => a.UserId == userId && a.UnassignedAt == null))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskItem>> GetByCreatorAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.CreatedById == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetAllPaginatedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }


    public async Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByStatusPaginatedAsync(
        TaskStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.Status == status);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }


    public async Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByPriorityPaginatedAsync(
        TaskPriority priority,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.Priority == priority);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByAssigneePaginatedAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.Assignments.Any(a => a.UserId == userId && a.UnassignedAt == null));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(IEnumerable<TaskItem> TaskItems, int TotalCount)> GetByCreatorPaginatedAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignments.Where(a => a.UnassignedAt == null))
            .Include(t => t.Comments)
            .Where(t => t.CreatedById == userId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        await _context.Tasks.AddAsync(task, cancellationToken);
    }

    public Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _context.Tasks.Update(task);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks.FindAsync(new object[] { id }, cancellationToken);
        if (task != null)
        {
            _context.Tasks.Remove(task);
        }
    }

    public async Task<TaskAssignment?> GetAssignmentAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.TaskAssignments
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.TaskId == taskId && a.UserId == userId, cancellationToken);
    }

    public async Task AddAssignmentAsync(TaskAssignment assignment, CancellationToken cancellationToken = default)
    {
        await _context.TaskAssignments.AddAsync(assignment, cancellationToken);
    }
}