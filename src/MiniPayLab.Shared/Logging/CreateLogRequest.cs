namespace MiniPayLab.Shared.Logging;

public sealed record CreateLogRequest(
    DateTime Timestamp,
    string Level,
    string ServiceName,
    string Environment,
    string Message,
    string? ExceptionType = null,
    string? StackTrace = null,
    string? TraceId = null,
    string[]? Tags = null,
    object? Metadata = null);