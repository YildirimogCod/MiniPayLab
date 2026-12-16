using System.Net.Http.Json;
using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MiniPayLab.Shared.Logging;

public sealed class LogAiDispatcher(
    Channel<CreateLogRequest> channel,
    IHttpClientFactory httpClientFactory,
    IOptions<LogAiOptions> options,
    ILogger<LogAiDispatcher> logger) : BackgroundService
{
    public const string HttpClientName = "LogAi";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var log in channel.Reader.ReadAllAsync(stoppingToken))
        {
            if (!options.Value.Enabled)
            {
                continue;
            }

            try
            {
                var client = httpClientFactory.CreateClient(HttpClientName);
                using var response = await client.PostAsJsonAsync("/api/logs", log, stoppingToken);

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("LogAi HTTP {StatusCode} döndü (TraceId: {TraceId})",
                        (int)response.StatusCode, log.TraceId);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                // LogAi kapalı veya erişilemezse sadece lokal konsola uyarı düş, servisi bozma
                logger.LogWarning("LogAi'ye log gönderilemedi: {Reason}", ex.Message);
            }
        }
    }
}