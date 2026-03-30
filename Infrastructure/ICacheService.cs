namespace RagFlowCli.Infrastructure;

/// <summary>
/// 缓存服务接口
/// </summary>
public interface ICacheService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan? expiration = null);
    void Remove(string key);
    bool Exists(string key);
}
