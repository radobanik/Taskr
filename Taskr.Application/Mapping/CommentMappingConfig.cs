using Mapster;
using Taskr.Application.Commands.Comments.AddComment;
using Taskr.Application.DTOs;
using Taskr.Domain.Entities;

namespace Taskr.Application.Mapping;

public class CommentMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Comment, CommentDto>()
            .Map(dest => dest.Author, src => src.Author);
        
        config.NewConfig<CommentDto, Comment>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.TaskId)
            .Ignore(dest => dest.AuthorId)
            .Ignore(dest => dest.CreatedAt)
            .Ignore(dest => dest.UpdatedAt!)
            .Ignore(dest => dest.Task)
            .Ignore(dest => dest.Author);
        
        config.NewConfig<AddCommentCommand, Comment>()
            .Map(dest => dest.TaskId, src => src.TaskId)
            .Map(dest => dest.Content, src => src.Content)
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.AuthorId)
            .Ignore(dest => dest.CreatedAt)
            .Ignore(dest => dest.UpdatedAt!)
            .Ignore(dest => dest.Task)
            .Ignore(dest => dest.Author);
    }
}