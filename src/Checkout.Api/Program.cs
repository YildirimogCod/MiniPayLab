using MiniPayLab.Shared;
using MiniPayLab.Shared.Logging;
using MiniPayLab.Shared.Tracing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogAi(
    builder.Configuration,
    builder.Environment.EnvironmentName,
    ServiceNames.CheckoutApi);

builder.Services.AddTransient<TraceIdDelegatingHandler>();
builder.Services.AddHttpClient("inventory", client =>
{
    client.BaseAddress = new Uri("http://localhost:5102");
}).AddHttpMessageHandler<TraceIdDelegatingHandler>();

builder.Services.AddHttpClient("payment-gateway", client =>
{
    client.BaseAddress = new Uri("http://localhost:5103");
}).AddHttpMessageHandler<TraceIdDelegatingHandler>();

var app = builder.Build();

app.UseMiddleware<TraceIdMiddleware>();

app.MapGet("/health", () => Results.Ok(new
{
    service = ServiceNames.CheckoutApi,
    status = "healthy",
    traceId = TraceContext.Current,
    utcTime = DateTime.UtcNow
}));

app.MapGet("/debug/trace-chain", async (IHttpClientFactory httpClientFactory, ILogAiClient logAi, CancellationToken ct) =>
{
    logAi.Info(
        "Checkout zincir testi başladı",
        tags: ["trace-test", "checkout"],
        metadata: new { step = 1 });

    var inventoryClient = httpClientFactory.CreateClient("inventory");
    var inventoryResponse = await inventoryClient.GetFromJsonAsync<object>("/debug/step", ct);

    var gatewayClient = httpClientFactory.CreateClient("payment-gateway");
    var paymentResponse = await gatewayClient.GetFromJsonAsync<object>("/debug/step", ct);

    logAi.Info(
        "Checkout zincir testi tamamlandı",
        tags: ["trace-test", "checkout"],
        metadata: new { step = 5 });

    return Results.Ok(new
    {
        service = ServiceNames.CheckoutApi,
        traceId = TraceContext.Current,
        inventory = inventoryResponse,
        paymentGateway = paymentResponse
    });
});

app.Run();
