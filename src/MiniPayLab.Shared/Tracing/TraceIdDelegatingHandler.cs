namespace MiniPayLab.Shared.Tracing;

/// <summary>
/// Outbound HttpClient handler that automatically forwards the active X-Trace-Id
/// from TraceContext to downstream microservice requests.
/// </summary>
public sealed class TraceIdDelegatingHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var traceId = TraceContext.Current;
        if (!string.IsNullOrWhiteSpace(traceId) && !request.Headers.Contains(TraceConstants.HeaderName))
        {
            request.Headers.TryAddWithoutValidation(TraceConstants.HeaderName, traceId);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
