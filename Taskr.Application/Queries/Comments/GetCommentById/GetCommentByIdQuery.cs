using MediatR;
using Taskr.Application.DTOs;

namespace Taskr.Application.Queries.Comments.GetCommentById;

public class GetCommentByIdQuery : IRequest<CommentDto>
{
    public Guid CommentId { get; set; }
}