using Microsoft.AspNetCore.Http;

namespace MiniPayLab.Shared.Tracing;

/// <summary>
/// Reads or generates X-Trace-Id on incoming requests, echoes it in the response,
/// and binds it to TraceContext for the lifetime of the request.
/// </summary>
public sealed class TraceIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var incoming = context.Request.Headers[TraceConstants.HeaderName].FirstOrDefault();
        var traceId = !string.IsNullOrWhiteSpace(incoming)
            ? incoming.Trim()
            : TraceContext.NewTraceId();

        context.Response.Headers[TraceConstants.HeaderName] = traceId;

        using (TraceContext.BeginScope(traceId))
        {
            await next(context);
        }
    }
}
