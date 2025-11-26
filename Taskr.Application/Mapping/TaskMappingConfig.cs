using Mapster;
using Taskr.Application.DTOs;
using Taskr.Domain.Entities;
using Taskr.Domain.Enums;
using TaskStatus = Taskr.Domain.Enums.TaskPriority;

namespace Taskr.Application.Mapping;

public class TaskMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<TaskItem, TaskSummaryDto>()
            .Map(dest => dest.Status, src => src.Status.ToString())
            .Map(dest => dest.Priority, src => src.Priority.ToString())
            .Map(dest => dest.AssigneeCount, src => src.Assignments.Count(a => a.IsActive))
            .Map(dest => dest.CommentCount, src => src.Comments.Count);
        
        config.NewConfig<TaskItem, TaskDto>()
            .Map(dest => dest.Status, src => src.Status.ToString())
            .Map(dest => dest.Priority, src => src.Priority.ToString())
            .Map(dest => dest.CreatedBy, src => src.CreatedBy)
            .Map(dest => dest.Assignees,
                src => src.Assignments
                    .Where(a => a.IsActive)
                    .Select(a => a.User))
            .Map(dest => dest.Comments, src => src.Comments);
        
        config.NewConfig<TaskDto, TaskItem>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.CreatedAt)
            .Ignore(dest => dest.UpdatedAt)
            .Ignore(dest => dest.CreatedById)
            .Ignore(dest => dest.CreatedBy)
            .Ignore(dest => dest.Assignments)
            .Ignore(dest => dest.Comments)
            .Map(dest => dest.Status, src => Enum.Parse<TaskStatus>(src.Status))
            .Map(dest => dest.Priority, src => Enum.Parse<TaskPriority>(src.Priority));
    }
}