using MiniPayLab.Shared;
using MiniPayLab.Shared.Logging;
using MiniPayLab.Shared.Tracing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogAi(
    builder.Configuration,
    builder.Environment.EnvironmentName,
    ServiceNames.InventoryApi);

var app = builder.Build();

app.UseMiddleware<TraceIdMiddleware>();

app.MapGet("/health", () => Results.Ok(new
{
    service = ServiceNames.InventoryApi,
    status = "healthy",
    traceId = TraceContext.Current,
    utcTime = DateTime.UtcNow
}));

app.MapGet("/debug/step", (ILogAiClient logAi) =>
{
    logAi.Info(
        "Inventory stok kontrolü simüle edildi",
        tags: ["trace-test", "inventory"],
        metadata: new { step = 2 });

    return Results.Ok(new
    {
        service = ServiceNames.InventoryApi,
        traceId = TraceContext.Current,
        step = 2
    });
});

app.Run();
