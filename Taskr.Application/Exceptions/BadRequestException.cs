using Microsoft.AspNetCore.Http;

namespace Taskr.Application.Exceptions;

public class BadRequestException : BaseException
{
    public BadRequestException(string message)
        : base(message, StatusCodes.Status400BadRequest)
    {
    }
}