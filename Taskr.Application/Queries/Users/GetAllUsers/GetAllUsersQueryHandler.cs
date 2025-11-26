using Mapster;
using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;
using Taskr.Domain.Interfaces;

namespace Taskr.Application.Queries.Users.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, PaginatedResponse<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<PaginatedResponse<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var paginatedUsers = await _userRepository.GetAllPaginatedAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var dtos = paginatedUsers.Users.Adapt<List<UserDto>>();

        return new PaginatedResponse<UserDto>(
            dtos,
            paginatedUsers.TotalCount,
            request.PageNumber,
            request.PageSize);
    }
}