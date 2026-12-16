using MiniPayLab.Shared;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    service = ServiceNames.PaymentGatewayApi,
    status = "healthy",
    utcTime = DateTime.UtcNow
}));

app.Run();
