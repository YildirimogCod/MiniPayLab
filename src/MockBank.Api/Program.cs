using MiniPayLab.Shared;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    service = ServiceNames.MockBankApi,
    status = "healthy",
    utcTime = DateTime.UtcNow
}));

app.Run();
