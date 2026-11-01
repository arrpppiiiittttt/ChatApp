using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ChatAppwithAI.Middleware;

/// <summary>
/// Global exception handler — catches any unhandled exception in the pipeline
/// and returns a consistent RFC 7807 ProblemDetails JSON response.
///
/// Registered via builder.Services.AddExceptionHandler<GlobalExceptionHandler>()
/// and activated via app.UseExceptionHandler() in Program.cs.
///
/// Important for SSE endpoints: once the HTTP response has started streaming,
/// this handler cannot change the status code. SSE error events must be sent
/// as SSE data frames within the stream itself — not as HTTP error responses.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, title) = exception switch
        {
            // Map domain/application exceptions to appropriate HTTP status codes here
            // as we add them in later phases.
            ArgumentException  => (StatusCodes.Status400BadRequest,  "Bad Request"),
            KeyNotFoundException => (StatusCodes.Status404NotFound,   "Not Found"),
            _                  => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title  = title,
            // In production, avoid leaking exception.Message — log it and return a generic message.
            Detail = exception.Message
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
