using System.Diagnostics;

namespace RagFlowCli.Diagnostics;

public class PerformanceTracker : IDisposable
{
    private readonly Stopwatch _stopwatch;
    private readonly string _operation;
    private readonly RagFlowDiagnosticListener _listener;
    private readonly object? _context;
    private bool _disposed;

    public PerformanceTracker(string operation, RagFlowDiagnosticListener listener, object? context = null)
    {
        _operation = operation;
        _listener = listener;
        _context = context;
        _stopwatch = Stopwatch.StartNew();
        
        _listener.WriteApiCallStart(operation, context);
    }

    public long ElapsedMilliseconds => _stopwatch.ElapsedMilliseconds;

    public void Dispose()
    {
        if (!_disposed)
        {
            _stopwatch.Stop();
            _listener.WriteApiCallStop(_operation, _stopwatch.ElapsedMilliseconds, _context);
            _disposed = true;
        }
    }
}

public class PerformanceStatistics
{
    private readonly object _lock = new();
    private readonly List<long> _durations = new();
    
    public string Operation { get; }
    public int CallCount { get; private set; }
    public int ErrorCount { get; private set; }
    public long TotalDurationMs { get; private set; }
    public long MinDurationMs { get; private set; } = long.MaxValue;
    public long MaxDurationMs { get; private set; } = long.MinValue;

    public PerformanceStatistics(string operation) => Operation = operation;

    public void RecordCall(long durationMs, bool success)
    {
        lock (_lock)
        {
            CallCount++;
            if (!success) ErrorCount++;
            TotalDurationMs += durationMs;
            MinDurationMs = Math.Min(MinDurationMs, durationMs);
            MaxDurationMs = Math.Max(MaxDurationMs, durationMs);
            _durations.Add(durationMs);
        }
    }

    public double AverageDurationMs => CallCount > 0 ? (double)TotalDurationMs / CallCount : 0;

    public double Percentile95
    {
        get
        {
            lock (_lock)
            {
                if (_durations.Count == 0) return 0;
                var sorted = _durations.OrderBy(d => d).ToList();
                var index = (int)Math.Ceiling(sorted.Count * 0.95) - 1;
                return sorted[Math.Max(0, index)];
            }
        }
    }

    public double SuccessRate => CallCount > 0 ? (double)(CallCount - ErrorCount) / CallCount * 100 : 0;
}
