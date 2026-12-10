using BSUIR_Leuchyshyn.UI.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Xunit;

namespace BSUIR_Leuchyshyn.Tests;

public class LogMiddlewareTests
{
    [Theory]
    [InlineData(200, false)]
    [InlineData(201, false)]
    [InlineData(204, false)]
    [InlineData(302, true)]
    [InlineData(401, true)]
    [InlineData(403, true)]
    [InlineData(404, true)]
    [InlineData(500, true)]
    public async Task LogsOnlyNonSuccessStatuses(int status, bool shouldLog)
    {
        var logger = new CaptureLogger();
        var middleware = new LogMiddleware(context =>
        {
            context.Response.StatusCode = status;
            return Task.CompletedTask;
        }, logger);
        var http = new DefaultHttpContext();
        http.Request.Method = "GET";
        http.Request.Path = "/example";
        http.Request.QueryString = new QueryString("?code=secret-test-value");

        await middleware.InvokeAsync(http);

        Assert.Equal(shouldLog, logger.Messages.Count > 0);
        if (shouldLog)
        {
            var message = Assert.Single(logger.Messages);
            Assert.Contains("/example", message);
            Assert.Contains(status.ToString(), message);
            Assert.DoesNotContain("secret-test-value", message);
        }
    }

    private sealed class CaptureLogger : ILogger<LogMiddleware>
    {
        public List<string> Messages { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Messages.Add(formatter(state, exception));
    }
}
