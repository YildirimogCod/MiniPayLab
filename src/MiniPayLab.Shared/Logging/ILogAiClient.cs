using System.Threading.Channels;
using MiniPayLab.Shared.Tracing;

namespace MiniPayLab.Shared.Logging;

public interface ILogAiClient
{
    void Info(string message, string[]? tags = null, object? metadata = null);
    void Warning(string message, string[]? tags = null, object? metadata = null);
    void Error(string message, Exception? exception = null, string[]? tags = null, object? metadata = null);
    void Critical(string message, Exception? exception = null, string[]? tags = null, object? metadata = null);
}

public sealed class LogAiClient(
    Channel<CreateLogRequest> channel,
    string serviceName,
    string environment) : ILogAiClient
{
    public void Info(string message, string[]? tags = null, object? metadata = null)
        => Enqueue("Info", message, null, tags, metadata);

    public void Warning(string message, string[]? tags = null, object? metadata = null)
        => Enqueue("Warning", message, null, tags, metadata);

    public void Error(string message, Exception? exception = null, string[]? tags = null, object? metadata = null)
        => Enqueue("Error", message, exception, tags, metadata);

    public void Critical(string message, Exception? exception = null, string[]? tags = null, object? metadata = null)
        => Enqueue("Critical", message, exception, tags, metadata);

    private void Enqueue(string level, string message, Exception? ex, string[]? tags, object? metadata)
    {
        var request = new CreateLogRequest(
            Timestamp: DateTime.UtcNow,
            Level: level,
            ServiceName: serviceName,
            Environment: environment,
            Message: message,
            ExceptionType: ex?.GetType().Name,
            StackTrace: ex?.StackTrace,
            TraceId: TraceContext.Current,
            Tags: tags,
            Metadata: metadata);

        // Non-blocking: kuyruk doluysa DropOldest devreye girer, ana istek asla beklemez
        channel.Writer.TryWrite(request);
    }
}