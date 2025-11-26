using MediatR;
using Taskr.Application.DTOs;

namespace Taskr.Application.Commands.Auth.Login;

public class LoginUserCommand : IRequest<LoggedUserDto>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}