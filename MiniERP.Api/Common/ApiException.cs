using Microsoft.AspNetCore.Http;

namespace MiniERP.Api.Common;

public abstract class ApiException : Exception
{
    protected ApiException(
        string message,
        int statusCode)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}

public sealed class NotFoundException : ApiException
{
    public NotFoundException(string message)
        : base(
            message,
            StatusCodes.Status404NotFound)
    {
    }
}

public sealed class ConflictException : ApiException
{
    public ConflictException(string message)
        : base(
            message,
            StatusCodes.Status409Conflict)
    {
    }
}

public sealed class BadRequestException : ApiException
{
    public BadRequestException(string message)
        : base(
            message,
            StatusCodes.Status400BadRequest)
    {
    }
}

public sealed class AppUnauthorizedException : ApiException
{
    public AppUnauthorizedException(string message)
        : base(
            message,
            StatusCodes.Status401Unauthorized)
    {
    }
}

public sealed class AppForbiddenException : ApiException
{
    public AppForbiddenException(string message)
        : base(
            message,
            StatusCodes.Status403Forbidden)
    {
    }
}
