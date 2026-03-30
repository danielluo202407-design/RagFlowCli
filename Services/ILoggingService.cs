using Microsoft.Extensions.Logging;

namespace RagFlowCli.Services;

/// <summary>
/// 日志服务 - 提供统一的日志记录功能
/// </summary>
public interface ILoggingService
{
    /// <summary>
    /// 记录调试信息
    /// </summary>
    void Debug(string message, params object[] args);

    /// <summary>
    /// 记录信息
    /// </summary>
    void Info(string message, params object[] args);

    /// <summary>
    /// 记录警告
    /// </summary>
    void Warning(string message, params object[] args);

    /// <summary>
    /// 记录错误
    /// </summary>
    void Error(string message, Exception? ex = null, params object[] args);

    /// <summary>
    /// 记录关键错误
    /// </summary>
    void Critical(string message, Exception? ex = null, params object[] args);

    /// <summary>
    /// 记录性能追踪
    /// </summary>
    void TrackPerformance(string operation, long elapsedMs);
}
