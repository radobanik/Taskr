using Taskr.Domain.Entities;

namespace Taskr.Domain.Interfaces;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<Comment>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Comment>> GetByTaskIdAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Comment>> GetByAuthorIdAsync(Guid authorId, CancellationToken cancellationToken = default);
    
    Task<(IEnumerable<Comment> Comments, int TotalCount)> GetAllPaginatedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Comment> Comments, int TotalCount)> GetByTaskIdPaginatedAsync(Guid taskId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Comment> Comments, int TotalCount)> GetByAuthorIdPaginatedAsync(Guid authorId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    
    Task AddAsync(Comment comment, CancellationToken cancellationToken = default);
    Task UpdateAsync(Comment comment, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}