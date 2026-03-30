namespace RagFlowCli.Application.DTOs;

/// <summary>
/// 更新数据集请求
/// </summary>
public class UpdateDatasetRequest
{
    public string DatasetId { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Avatar { get; set; }
    public string? EmbeddingModel { get; set; }
    public string? Permission { get; set; }
    public int? Pagerank { get; set; }
    public string? ChunkMethod { get; set; }
}
