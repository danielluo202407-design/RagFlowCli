using Microsoft.Extensions.Logging;

namespace RagFlowCli.Middleware;

/// <summary>
/// 中间件管道
/// </summary>
public class MiddlewarePipeline
{
    private readonly List<IMiddleware> _middlewares = new();
    private readonly ILogger _logger;

    public MiddlewarePipeline(ILogger logger)
    {
        _logger = logger;
    }

    public MiddlewarePipeline Use<T>() where T : IMiddleware, new()
    {
        _middlewares.Add(new T());
        _logger.LogInformation("Registered middleware: {MiddlewareType}", typeof(T).Name);
        return this;
    }

    public MiddlewarePipeline Use(IMiddleware middleware)
    {
        _middlewares.Add(middleware);
        _logger.LogInformation("Registered middleware: {MiddlewareType}", middleware.GetType().Name);
        return this;
    }

    public async Task ExecuteAsync(Context context)
    {
        if (_middlewares.Count == 0)
        {
            _logger.LogWarning("No middleware registered");
            return;
        }

        int currentIndex = 0;
        
        Task Next()
        {
            currentIndex++;
            return currentIndex < _middlewares.Count
                ? _middlewares[currentIndex].InvokeAsync(context, Next)
                : Task.CompletedTask;
        }

        _logger.LogInformation("Executing middleware pipeline with {Count} middlewares", _middlewares.Count);
        await _middlewares[0].InvokeAsync(context, Next);
        _logger.LogInformation("Middleware pipeline execution completed");
    }
}
