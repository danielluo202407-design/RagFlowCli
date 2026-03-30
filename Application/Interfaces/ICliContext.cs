namespace RagFlowCli.Application.Interfaces;

/// <summary>
/// CLI 上下文接口
/// </summary>
public interface ICliContext
{
    string? BaseUrl { get; set; }
    string? ApiKey { get; set; }
    List<string>? DefaultDatasetIds { get; set; }
    int? DefaultTopK { get; set; }
    string? DefaultChatId { get; set; }
    string? DefaultAgentId { get; set; }
    string? DefaultModel { get; set; }
}
