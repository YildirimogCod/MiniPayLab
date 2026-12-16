using MiniPayLab.Shared;
using MiniPayLab.Shared.Logging;
using MiniPayLab.Shared.Tracing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogAi(
    builder.Configuration,
    builder.Environment.EnvironmentName,
    ServiceNames.MockBankApi);

var app = builder.Build();

app.UseMiddleware<TraceIdMiddleware>();

app.MapGet("/health", () => Results.Ok(new
{
    service = ServiceNames.MockBankApi,
    status = "healthy",
    traceId = TraceContext.Current,
    utcTime = DateTime.UtcNow
}));

app.MapGet("/debug/step", (ILogAiClient logAi) =>
{
    logAi.Info(
        "MockBank 3D adımı simüle edildi",
        tags: ["trace-test", "bank"],
        metadata: new { step = 4 });

    return Results.Ok(new
    {
        service = ServiceNames.MockBankApi,
        traceId = TraceContext.Current,
        step = 4
    });
});

app.Run();
