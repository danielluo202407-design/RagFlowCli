namespace RagFlowCli.Middleware;

/// <summary>
/// 参数验证中间件
/// </summary>
public class ValidationMiddleware : IMiddleware
{
    public async Task InvokeAsync(Context context, Func<Task> next)
    {
        // 验证必要的上下文参数
        if (string.IsNullOrEmpty(context.Command))
        {
            throw new InvalidOperationException("Command cannot be empty");
        }

        await next();
    }
}
