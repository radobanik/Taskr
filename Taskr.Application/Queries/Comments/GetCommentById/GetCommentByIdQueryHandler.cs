using Mapster;
using MediatR;
using Taskr.Application.DTOs;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Queries.Comments.GetCommentById;

public class GetCommentByIdQueryHandler : IRequestHandler<GetCommentByIdQuery, CommentDto>
{
    private readonly ITaskRepository _taskRepository;

    public GetCommentByIdQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<CommentDto> Handle(GetCommentByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByCommentIdAsync(request.CommentId, cancellationToken);
        var comment = task.Comments.FirstOrDefault(c => c.Id == request.CommentId);
        
        return comment.Adapt<CommentDto>();
    }
}