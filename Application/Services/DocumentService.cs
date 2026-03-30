using RagFlowCli.Models;

using RagFlowCli.Services;

namespace RagFlowCli.Application.Services;

/// <summary>
/// 文档服务接口
/// </summary>
public interface IDocumentService
{
    Task<List<Document>> UploadAsync(string datasetId, List<string> filePaths, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string datasetId, string documentId, string? name = null, CancellationToken cancellationToken = default);
    Task<List<Document>> ListAsync(string datasetId, int page = 1, int pageSize = 30, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string datasetId, List<string> ids, CancellationToken cancellationToken = default);
    Task<bool> ParseAsync(string datasetId, List<string> documentIds, CancellationToken cancellationToken = default);
}

/// <summary>
/// 文档服务实现
/// </summary>
public class DocumentService : IDocumentService
{
    private readonly IRagFlowService _ragFlowService;

    public DocumentService(IRagFlowService ragFlowService)
    {
        _ragFlowService = ragFlowService;
    }

    public async Task<List<Document>> UploadAsync(string datasetId, List<string> filePaths, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.UploadDocumentsAsync(datasetId, filePaths, cancellationToken);
    }

    public async Task<bool> UpdateAsync(string datasetId, string documentId, string? name = null, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.UpdateDocumentAsync(datasetId, documentId, name, cancellationToken: cancellationToken);
    }

    public async Task<List<Document>> ListAsync(string datasetId, int page = 1, int pageSize = 30, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.ListDocumentsAsync(datasetId, page, pageSize, cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteAsync(string datasetId, List<string> ids, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.DeleteDocumentsAsync(datasetId, ids, cancellationToken);
    }

    public async Task<bool> ParseAsync(string datasetId, List<string> documentIds, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.ParseDocumentsAsync(datasetId, documentIds, cancellationToken);
    }
}
