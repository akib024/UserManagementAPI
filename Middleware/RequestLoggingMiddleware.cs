using System.Diagnostics;

namespace UserManagementAPI.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;

        logger.LogInformation(
            "[REQUEST]  {Method} {Path} — {Time}",
            method, path, DateTime.UtcNow.ToString("o")
        );

        await next(context);

        stopwatch.Stop();
        logger.LogInformation(
            "[RESPONSE] {Method} {Path} — Status: {StatusCode} — Duration: {Ms}ms",
            method, path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds
        );
    }
}
