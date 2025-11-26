using Microsoft.AspNetCore.Http;

namespace Taskr.Application.Exceptions;

public class NotFoundException : BaseException
{
    public NotFoundException(string message)
        : base(message, StatusCodes.Status404NotFound)
    {
    }

    public NotFoundException(string entity, object id)
        : base($"{entity} with id '{id}' was not found.", StatusCodes.Status404NotFound)
    {
    }
}
