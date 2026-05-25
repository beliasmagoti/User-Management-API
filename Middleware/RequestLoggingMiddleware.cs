namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware for logging HTTP requests and responses for auditing purposes.
/// Logs: HTTP method, request path, and response status code.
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
        var httpMethod = context.Request.Method;
        var requestPath = context.Request.Path;
        var startTime = DateTime.UtcNow;

        // Store original response body stream
        var originalResponseBody = context.Response.Body;

        using (var memoryStream = new MemoryStream())
        {
            // Replace response body stream with memory stream for logging
            context.Response.Body = memoryStream;

            try
            {
                await _next(context);
            }
            finally
            {
                var statusCode = context.Response.StatusCode;
                var duration = DateTime.UtcNow - startTime;

                _logger.LogInformation(
                    "HTTP {HttpMethod} {RequestPath} returned {StatusCode} in {Duration}ms",
                    httpMethod,
                    requestPath,
                    statusCode,
                    duration.TotalMilliseconds);

                // Copy response body to original stream
                await memoryStream.CopyToAsync(originalResponseBody);
                context.Response.Body = originalResponseBody;
            }
        }
    }
}
