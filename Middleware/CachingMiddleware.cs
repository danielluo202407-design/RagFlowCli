using RagFlowCli.Infrastructure;

namespace RagFlowCli.Middleware;

/// <summary>
/// 缓存中间件
/// </summary>
public class CachingMiddleware : IMiddleware
{
    private readonly ICacheService _cacheService;

    public CachingMiddleware(ICacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public async Task InvokeAsync(Context context, Func<Task> next)
    {
        // 检查是否有缓存键
        if (context.Items.TryGetValue("cacheKey", out var cacheKeyObj) && cacheKeyObj is string cacheKey)
        {
            // 尝试从缓存获取
            if (_cacheService.Exists(cacheKey))
            {
                // 缓存命中，可以直接返回或使用缓存数据
                // 具体实现取决于命令处理器
            }
        }

        await next();

        // 执行后可以缓存结果
        if (context.Items.TryGetValue("cacheKey", out cacheKeyObj) && cacheKeyObj is string key)
        {
            if (context.Items.TryGetValue("cacheValue", out var cacheValue) && context.Items.TryGetValue("cacheExpiration", out var cacheExpirationObj) && cacheExpirationObj is TimeSpan cacheExpiration)
            {
                _cacheService.Set(key, cacheValue, cacheExpiration);
            }
        }
    }
}
