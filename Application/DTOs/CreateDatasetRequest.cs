namespace RagFlowCli.Application.DTOs;

/// <summary>
/// 创建数据集请求
/// </summary>
public class CreateDatasetRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Avatar { get; set; }
    public string? EmbeddingModel { get; set; }
    public string? Permission { get; set; }
    public string? ChunkMethod { get; set; }
}
