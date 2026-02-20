using System.Diagnostics;

namespace CozyComfort.API.Middlewares;

/// <summary>
/// Middleware that logs incoming HTTP requests and outgoing responses,
/// including request method, path, status code, and response time.
/// Useful for monitoring and debugging API performance.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestPath = context.Request.Path;
        var requestMethod = context.Request.Method;

        _logger.LogInformation("-> {Method} {Path} started", requestMethod, requestPath);

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var statusCode = context.Response.StatusCode;

            _logger.LogInformation("<- {Method} {Path} completed with {StatusCode} in {ElapsedMs}ms",
                requestMethod, requestPath, statusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}
