namespace UserManagementAPI.Middleware;

public class TokenAuthenticationMiddleware(
    RequestDelegate next,
    IConfiguration config,
    ILogger<TokenAuthenticationMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            logger.LogWarning("[AUTH] Missing or malformed Authorization header — {Path}",
                context.Request.Path);
            await WriteUnauthorized(context, "Authorization token is missing.");
            return;
        }

        var token = authHeader["Bearer ".Length..].Trim();
        var validToken = config["Auth:ValidToken"];

        if (token != validToken)
        {
            logger.LogWarning("[AUTH] Invalid token attempt — {Path}", context.Request.Path);
            await WriteUnauthorized(context, "Invalid or expired token.");
            return;
        }

        logger.LogInformation("[AUTH] Token validated successfully — {Path}", context.Request.Path);
        await next(context);
    }

    private static async Task WriteUnauthorized(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = message });
    }
}
