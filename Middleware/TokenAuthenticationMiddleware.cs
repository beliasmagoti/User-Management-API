using System.Net;
using System.Text.Json;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware for token-based authentication.
/// Validates tokens from incoming requests and allows access only to authenticated users.
/// </summary>
public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;
    private const string AuthorizationHeader = "Authorization";
    private const string BearerScheme = "Bearer";

    // Simple hardcoded tokens for demo (replace with proper token validation)
    private static readonly List<string> ValidTokens = new()
    {
        "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.demo_token_1",
        "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.demo_token_2"
    };

    public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for health check endpoints and documentation
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;
        if (path.Contains("/health") || path.Contains("/openapi") || path.Contains("/swagger"))
        {
            await _next(context);
            return;
        }

        if (!ValidateToken(context, out var token))
        {
            _logger.LogWarning("Unauthorized request: Invalid or missing token");
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new
            {
                message = "Unauthorized: Invalid or missing authentication token",
                statusCode = 401
            };

            await context.Response.WriteAsJsonAsync(response);
            return;
        }

        _logger.LogInformation("Request authorized with token: {Token}", token[..20] + "...");
        await _next(context);
    }

    private bool ValidateToken(HttpContext context, out string token)
    {
        token = string.Empty;

        if (!context.Request.Headers.TryGetValue(AuthorizationHeader, out var authHeader))
        {
            return false;
        }

        var authHeaderValue = authHeader.ToString();
        if (!authHeaderValue.StartsWith(BearerScheme + " ", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        token = authHeaderValue[BearerScheme.Length..].Trim();

        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        return ValidTokens.Contains(token);
    }
}
