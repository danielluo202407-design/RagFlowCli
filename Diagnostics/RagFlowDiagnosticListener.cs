using System.Diagnostics;

namespace RagFlowCli.Diagnostics;

public class RagFlowDiagnosticListener : DiagnosticListener, IDisposable
{
    public const string DiagnosticSourceName = "RagFlowCli";
    public const string ApiCallStartEvent = "RagFlowCli.ApiCall.Start";
    public const string ApiCallStopEvent = "RagFlowCli.ApiCall.Stop";
    public const string ApiCallErrorEvent = "RagFlowCli.ApiCall.Error";

    private bool _disposed;

    public RagFlowDiagnosticListener() : base(DiagnosticSourceName)
    {
    }

    public void WriteApiCallStart(string operation, object? request = null)
    {
        if (IsEnabled(ApiCallStartEvent))
        {
            Write(ApiCallStartEvent, new { Operation = operation, Request = request, Timestamp = Stopwatch.GetTimestamp() });
        }
    }

    public void WriteApiCallStop(string operation, long durationMs, object? response = null)
    {
        if (IsEnabled(ApiCallStopEvent))
        {
            Write(ApiCallStopEvent, new { Operation = operation, DurationMs = durationMs, Response = response });
        }
    }

    public void WriteApiCallError(string operation, Exception exception, long? durationMs = null)
    {
        if (IsEnabled(ApiCallErrorEvent))
        {
            Write(ApiCallErrorEvent, new { Operation = operation, Exception = exception, DurationMs = durationMs });
        }
    }

    public new void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            base.Dispose();
        }
    }
}
