using MediatR;
using Taskr.Application.DTOs;

namespace Taskr.Application.Queries.Users.GetUserById;

public class GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid UserId { get; set; }
}