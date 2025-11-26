using Mapster;
using Taskr.Application.Commands.Auth.Register;
using Taskr.Application.DTOs;
using Taskr.Domain.Entities;

namespace Taskr.Application.Mapping;

public class UserMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, UserDto>();
        
        config.NewConfig<RegisterUserCommand, User>()
            .Ignore(dest => dest.PasswordHash) 
            .Ignore(dest => dest.Role)
            .Ignore(dest => dest.CreatedTasks)
            .Ignore(dest => dest.TaskAssignments)
            .Ignore(dest => dest.Comments)
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.CreatedAt)
            .Ignore(dest => dest.UpdatedAt!);
        
        config.NewConfig<User, LoggedUserDto>()
            .Map(dest => dest.UserId, src => src.Id)
            .Map(dest => dest.Email, src => src.Email)
            .Map(dest => dest.FullName, src => $"{src.FirstName} {src.LastName}")
            .Ignore(dest => dest.Token);
    }
}