namespace MiniPayLab.Shared.Tracing;

/// <summary>
/// Holds the active X-Trace-Id for the current async execution flow via AsyncLocal.
/// </summary>
public static class TraceContext
{
    private static readonly AsyncLocal<string?> _current = new();

    public static string? Current => _current.Value;

    public static string NewTraceId() => $"trace-{Guid.NewGuid():N}"[..18];

    public static IDisposable BeginScope(string traceId)
    {
        var previous = _current.Value;
        _current.Value = traceId;
        return new Scope(previous);
    }

    private sealed class Scope(string? previous) : IDisposable
    {
        public void Dispose() => _current.Value = previous;
    }
}
