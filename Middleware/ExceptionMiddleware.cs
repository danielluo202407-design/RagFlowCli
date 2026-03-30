using Microsoft.Extensions.Logging;
using RagFlowCli.Utilities;

namespace RagFlowCli.Middleware;

/// <summary>
/// 异常处理中间件
/// </summary>
public class ExceptionMiddleware : IMiddleware
{
    private readonly ILogger? _logger;

    public ExceptionMiddleware(ILogger? logger = null)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(Context context, Func<Task> next)
    {
        try
        {
            await next();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Unhandled exception in middleware pipeline");
            ErrorHelper.WriteSmartError(ex, context.Command);
        }
    }
}
