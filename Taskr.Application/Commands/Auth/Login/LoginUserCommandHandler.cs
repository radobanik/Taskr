using Mapster;
using MediatR;
using Taskr.Application.DTOs;
using Taskr.Application.Exceptions;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Commands.Auth.Login;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoggedUserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginUserCommandHandler(
        IUserRepository userRepository,
        IPasswordService passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoggedUserDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user == null)
            throw new UnauthorizedException("Invalid email or password");
        
        var isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);

        if (!isPasswordValid)
            throw new UnauthorizedException("Invalid email or password");

        var loggedUser = user.Adapt<LoggedUserDto>();
        loggedUser.Token = _tokenService.GenerateToken(user.Email, user.Role.ToString(), user.Id);
        return loggedUser;
    }
}
