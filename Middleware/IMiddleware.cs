namespace RagFlowCli.Middleware;

/// <summary>
/// 中间件接口
/// </summary>
public interface IMiddleware
{
    Task InvokeAsync(Context context, Func<Task> next);
}
