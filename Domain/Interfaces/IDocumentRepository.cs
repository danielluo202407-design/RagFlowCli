using RagFlowCli.Models;

namespace RagFlowCli.Domain.Interfaces;

/// <summary>
/// 文档仓储接口
/// </summary>
public interface IDocumentRepository
{
    Task<List<Document>> UploadAsync(string datasetId, List<string> filePaths, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string datasetId, string documentId, Document document, CancellationToken cancellationToken = default);
    Task<byte[]> DownloadAsync(string datasetId, string documentId, CancellationToken cancellationToken = default);
    Task<List<Document>> ListAsync(string datasetId, int page = 1, int pageSize = 30, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string datasetId, List<string> ids, CancellationToken cancellationToken = default);
    Task<bool> ParseAsync(string datasetId, List<string> documentIds, CancellationToken cancellationToken = default);
}
