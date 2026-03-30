using Microsoft.Extensions.Logging;

namespace RagFlowCli.Middleware;

/// <summary>
/// 日志记录中间件
/// </summary>
public class LoggingMiddleware : IMiddleware
{
    private readonly ILogger _logger;

    public LoggingMiddleware(ILogger logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(Context context, Func<Task> next)
    {
        _logger.LogInformation("Starting execution of command: {Command}", context.Command);
        var startTime = DateTime.Now;
        
        try
        {
            await next();
            var elapsedMs = (DateTime.Now - startTime).TotalMilliseconds;
            _logger.LogInformation("Command {Command} completed successfully in {ElapsedMs}ms", context.Command, elapsedMs);
        }
        catch (Exception ex)
        {
            var elapsedMs = (DateTime.Now - startTime).TotalMilliseconds;
            _logger.LogError(ex, "Command {Command} failed after {ElapsedMs}ms", context.Command, elapsedMs);
            throw;
        }
    }
}
