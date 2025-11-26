using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;

namespace Taskr.Application.Queries.Comments.GetCommentsByTask;

public class GetCommentsByTaskQuery : PaginatedRequest, IRequest<PaginatedResponse<CommentDto>>
{
    public Guid TaskId { get; set; }
}