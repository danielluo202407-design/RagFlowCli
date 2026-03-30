namespace RagFlowCli.Infrastructure;

/// <summary>
/// HTTP 服务接口
/// </summary>
public interface IHttpService
{
    Task<T?> GetAsync<T>(string url, CancellationToken cancellationToken = default);
    Task<T?> PostAsync<T>(string url, object? body = null, CancellationToken cancellationToken = default);
    Task<T?> PutAsync<T>(string url, object? body = null, CancellationToken cancellationToken = default);
    Task<T?> DeleteAsync<T>(string url, object? body = null, CancellationToken cancellationToken = default);
    Task<byte[]> GetBytesAsync(string url, CancellationToken cancellationToken = default);
    Task<T?> UploadFileAsync<T>(string url, List<string> filePaths, CancellationToken cancellationToken = default);
}
