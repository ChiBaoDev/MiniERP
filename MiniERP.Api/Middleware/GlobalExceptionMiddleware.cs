using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Common;
using Npgsql;

namespace MiniERP.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;


    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }


    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }


    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        _logger.LogError(
            exception,
            "Unhandled exception occurred while processing request {Method} {Path}",
            context.Request.Method,
            context.Request.Path);


        var error = GetError(exception);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = error.StatusCode;

        var response = ApiResponse.Fail(
            error.Message,
            error.Errors);

        var json = JsonSerializer.Serialize(
            response,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

        await context.Response.WriteAsync(json);
    }


    private ErrorResponse GetError(Exception exception)
    {
        if (exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    x => x.Key,
                    x => x.Select(error => error.ErrorMessage).ToArray());

            return new ErrorResponse(
                StatusCodes.Status400BadRequest,
                "Validation failed",
                errors);
        }


        if (exception is ApiException apiException)
        {
            return new ErrorResponse(
                apiException.StatusCode,
                apiException.Message);
        }


        if (exception is DbUpdateException dbUpdateException)
        {
            return HandleDbUpdateException(dbUpdateException);
        }


        var message = exception.Message;

        if (IsNotFoundError(message))
        {
            return new ErrorResponse(
                StatusCodes.Status404NotFound,
                message);
        }


        if (IsConflictError(message))
        {
            return new ErrorResponse(
                StatusCodes.Status409Conflict,
                message);
        }


        if (IsBadRequestError(message))
        {
            return new ErrorResponse(
                StatusCodes.Status400BadRequest,
                message);
        }


        return new ErrorResponse(
            StatusCodes.Status500InternalServerError,
            "Internal server error");
    }


    private ErrorResponse HandleDbUpdateException(DbUpdateException exception)
    {
        if (exception.InnerException is PostgresException postgresException)
        {
            if (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return new ErrorResponse(
                    StatusCodes.Status409Conflict,
                    "Data already exists");
            }


            if (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            {
                return new ErrorResponse(
                    StatusCodes.Status400BadRequest,
                    "Invalid related data");
            }
        }


        return new ErrorResponse(
            StatusCodes.Status500InternalServerError,
            "Database error");
    }


    private bool IsNotFoundError(string message)
    {
        return message.Contains("not found", StringComparison.OrdinalIgnoreCase);
    }


    private bool IsConflictError(string message)
    {
        return message.Contains("already exists", StringComparison.OrdinalIgnoreCase)
            || message.Contains("Cannot delete", StringComparison.OrdinalIgnoreCase)
            || message.Contains("existing", StringComparison.OrdinalIgnoreCase);
    }


    private bool IsBadRequestError(string message)
    {
        return message.Contains("must be", StringComparison.OrdinalIgnoreCase)
            || message.Contains("cannot exceed", StringComparison.OrdinalIgnoreCase)
            || message.Contains("not enough", StringComparison.OrdinalIgnoreCase)
            || message.Contains("cannot be negative", StringComparison.OrdinalIgnoreCase)
            || message.Contains("invalid", StringComparison.OrdinalIgnoreCase);
    }


    private sealed record ErrorResponse(
        int StatusCode,
        string Message,
        Dictionary<string, string[]>? Errors = null);
}
