using Microsoft.AspNetCore.Http;

namespace Taskr.Application.Exceptions;

public class ForbiddenException : BaseException
{
    public ForbiddenException(string message = "Access forbidden.")
        : base(message, StatusCodes.Status403Forbidden)
    {
    }
}