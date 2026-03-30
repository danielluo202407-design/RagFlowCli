using RagFlowCli.Application.DTOs;
using RagFlowCli.Models;
using RagFlowCli.Services;

namespace RagFlowCli.Application.Services;

/// <summary>
/// 数据集服务接口
/// </summary>
public interface IDatasetService
{
    Task<Dataset> CreateAsync(CreateDatasetRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(List<string> ids, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(UpdateDatasetRequest request, CancellationToken cancellationToken = default);
    Task<List<Dataset>> ListAsync(int page = 1, int pageSize = 30, CancellationToken cancellationToken = default);
}

/// <summary>
/// 数据集服务实现
/// </summary>
public class DatasetService : IDatasetService
{
    private readonly IRagFlowService _ragFlowService;

    public DatasetService(IRagFlowService ragFlowService)
    {
        _ragFlowService = ragFlowService;
    }

    public async Task<Dataset> CreateAsync(CreateDatasetRequest request, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.CreateDatasetAsync(
            request.Name,
            request.Description,
            request.Avatar,
            request.EmbeddingModel,
            request.Permission,
            request.ChunkMethod,
            cancellationToken: cancellationToken
        );
    }

    public async Task<bool> DeleteAsync(List<string> ids, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.DeleteDatasetsAsync(ids, cancellationToken) ?? false;
    }

    public async Task<bool> UpdateAsync(UpdateDatasetRequest request, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.UpdateDatasetAsync(
            request.DatasetId,
            request.Name,
            request.Description,
            request.Avatar,
            request.EmbeddingModel,
            request.Permission,
            request.Pagerank,
            request.ChunkMethod,
            cancellationToken: cancellationToken
        );
    }

    public async Task<List<Dataset>> ListAsync(int page = 1, int pageSize = 30, CancellationToken cancellationToken = default)
    {
        return await _ragFlowService.ListDatasetsAsync(page, pageSize, cancellationToken: cancellationToken);
    }
}
