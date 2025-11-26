using System.Text.Json.Serialization;
using MediatR;
using Taskr.Application.DTOs;

namespace Taskr.Application.Commands.Comments.UpdateComment;

public class UpdateCommentCommand : IRequest<CommentDto>
{
    [JsonIgnore]
    public Guid CommentId { get; set; }
    public string Content { get; set; } = string.Empty;
}
