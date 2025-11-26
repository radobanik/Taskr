using MediatR;
using Taskr.Application.Common;
using Taskr.Application.DTOs;

namespace Taskr.Application.Queries.Users.GetAllUsers;

public class GetAllUsersQuery : PaginatedRequest, IRequest<PaginatedResponse<UserDto>>
{
}