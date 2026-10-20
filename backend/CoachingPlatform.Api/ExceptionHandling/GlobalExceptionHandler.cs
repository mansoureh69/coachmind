using CoachingPlatform.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CoachingPlatform.Api.ExceptionHandling;

/// <summary>
/// Central exception → HTTP status code mapping.
/// Maps domain/application exceptions to RFC 9457 ProblemDetails responses.
/// </summary>
internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            ValidationException           => (StatusCodes.Status400BadRequest,       "Validation Failed"),
            DomainException               => (StatusCodes.Status422UnprocessableEntity, "Domain Rule Violated"),
            InvalidSessionStateException  => (StatusCodes.Status409Conflict,          "Invalid Session State"),
            InvalidCoachStateException    => (StatusCodes.Status409Conflict,          "Invalid Coach State"),
            KeyNotFoundException          => (StatusCodes.Status404NotFound,          "Not Found"),
            UnauthorizedAccessException   => (StatusCodes.Status401Unauthorized,      "Unauthorized"),
            _                             => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };

        if (exception is ValidationException ve)
        {
            problem.Extensions["errors"] = ve.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
