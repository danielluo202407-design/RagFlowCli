namespace RagFlowCli.Application.DTOs;

/// <summary>
/// 数据集响应
/// </summary>
public class DatasetResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Avatar { get; set; }
    public string ChunkMethod { get; set; } = string.Empty;
    public string EmbeddingModel { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;
    public int ChunkCount { get; set; }
    public int DocumentCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public long CreateTime { get; set; }
    public long UpdateTime { get; set; }
}
