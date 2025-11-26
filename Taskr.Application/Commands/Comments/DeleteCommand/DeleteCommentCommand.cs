using MediatR;

namespace Taskr.Application.Commands.Comments.DeleteCommand;

public class DeleteCommentCommand : IRequest<Unit>
{
    public Guid CommentId { get; set; }
}