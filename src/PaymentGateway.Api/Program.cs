using MiniPayLab.Shared;
using MiniPayLab.Shared.Logging;
using MiniPayLab.Shared.Tracing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogAi(
    builder.Configuration,
    builder.Environment.EnvironmentName,
    ServiceNames.PaymentGatewayApi);

builder.Services.AddTransient<TraceIdDelegatingHandler>();
builder.Services.AddHttpClient("mockbank", client =>
{
    client.BaseAddress = new Uri("http://localhost:5104");
}).AddHttpMessageHandler<TraceIdDelegatingHandler>();

var app = builder.Build();

app.UseMiddleware<TraceIdMiddleware>();

app.MapGet("/health", () => Results.Ok(new
{
    service = ServiceNames.PaymentGatewayApi,
    status = "healthy",
    traceId = TraceContext.Current,
    utcTime = DateTime.UtcNow
}));

app.MapGet("/debug/step", async (IHttpClientFactory httpClientFactory, ILogAiClient logAi, CancellationToken ct) =>
{
    logAi.Info(
        "PaymentGateway bankaya yönlendiriyor",
        tags: ["trace-test", "psp"],
        metadata: new { step = 3 });

    var client = httpClientFactory.CreateClient("mockbank");
    var bankResponse = await client.GetFromJsonAsync<object>("/debug/step", ct);

    return Results.Ok(new
    {
        service = ServiceNames.PaymentGatewayApi,
        traceId = TraceContext.Current,
        step = 3,
        downstream = bankResponse
    });
});

app.Run();
