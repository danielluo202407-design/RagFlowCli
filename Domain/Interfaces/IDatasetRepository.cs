using RagFlowCli.Models;

namespace RagFlowCli.Domain.Interfaces;

/// <summary>
/// 数据集仓储接口
/// </summary>
public interface IDatasetRepository
{
    Task<Dataset> CreateAsync(Dataset dataset, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(List<string> ids, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Dataset dataset, CancellationToken cancellationToken = default);
    Task<List<Dataset>> ListAsync(int page = 1, int pageSize = 30, CancellationToken cancellationToken = default);
    Task<KnowledgeGraph?> GetKnowledgeGraphAsync(string datasetId, CancellationToken cancellationToken = default);
    Task<bool> DeleteKnowledgeGraphAsync(string datasetId, CancellationToken cancellationToken = default);
}
