namespace BSUIR_Leuchyshyn.UI.Middleware;

public sealed class LogMiddleware(RequestDelegate next, ILogger<LogMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        await next(context);
        var status = context.Response.StatusCode;
        if (status is < 200 or >= 300)
        {
            // Never log query values (OIDC code, state, etc.) or form credentials.
            logger.LogInformation("Request {Method} {Url} returns {StatusCode}",
                context.Request.Method, context.Request.PathBase + context.Request.Path, status);
        }
    }
}

public static class LogMiddlewareExtensions
{
    public static IApplicationBuilder UseLogMiddleware(this IApplicationBuilder builder) =>
        builder.UseMiddleware<LogMiddleware>();
}
