using System.Text.Json.Serialization;
using MediatR;
using Taskr.Application.DTOs;

namespace Taskr.Application.Commands.Comments.AddComment;

public class AddCommentCommand : IRequest<CommentDto>
{
    [JsonIgnore]
    public Guid TaskId { get; set; }
    public string Content { get; set; } = string.Empty;
}