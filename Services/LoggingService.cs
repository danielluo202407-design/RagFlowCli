using Microsoft.Extensions.Logging;

namespace RagFlowCli.Services;

/// <summary>
/// 日志服务实现 - 基于 Microsoft.Extensions.Logging 的统一日志记录
/// 支持调试、信息、警告、错误、关键等级别
/// </summary>
public class LoggingService : ILoggingService
{
    private readonly ILogger<LoggingService> _logger;
    private readonly bool _verbose;

    public LoggingService(ILogger<LoggingService> logger, bool verbose = false)
    {
        _logger = logger;
        _verbose = verbose;
    }

    public void Debug(string message, params object[] args)
    {
        if (_verbose || _logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug(message, args);
        }
    }

    public void Info(string message, params object[] args)
    {
        _logger.LogInformation(message, args);
    }

    public void Warning(string message, params object[] args)
    {
        _logger.LogWarning(message, args);
    }

    public void Error(string message, Exception? ex = null, params object[] args)
    {
        _logger.LogError(ex, message, args);
    }

    public void Critical(string message, Exception? ex = null, params object[] args)
    {
        _logger.LogCritical(ex, message, args);
    }

    public void TrackPerformance(string operation, long elapsedMs)
    {
        if (elapsedMs > 3000)
        {
            _logger.LogWarning("慢查询警告：{Operation} 耗时 {ElapsedMs}ms", operation, elapsedMs);
        }
        else
        {
            _logger.LogDebug("性能追踪：{Operation} 耗时 {ElapsedMs}ms", operation, elapsedMs);
        }
    }
}
