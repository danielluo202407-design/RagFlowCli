namespace RagFlowCli.Middleware;

/// <summary>
/// 中间件上下文
/// </summary>
public class Context
{
    public string Command { get; set; } = string.Empty;
    public IDictionary<string, object> Items { get; set; } = new Dictionary<string, object>();
    public CancellationToken CancellationToken { get; set; }
}
