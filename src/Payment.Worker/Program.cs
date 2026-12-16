using MiniPayLab.Shared;
using MiniPayLab.Shared.Logging;
using Payment.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogAi(
    builder.Configuration,
    builder.Environment.EnvironmentName,
    ServiceNames.PaymentWorker);

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
