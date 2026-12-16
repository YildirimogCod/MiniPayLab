using System.Threading.Channels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MiniPayLab.Shared.Logging;

public static class LogAiServiceCollectionExtensions
{
    public static IServiceCollection AddLogAi(
        this IServiceCollection services,
        IConfiguration configuration,
        string environmentName,
        string serviceName)
    {
        var section = configuration.GetSection(LogAiOptions.SectionName);
        services.Configure<LogAiOptions>(section);

        var opts = section.Get<LogAiOptions>() ?? new LogAiOptions();

        var channel = Channel.CreateBounded<CreateLogRequest>(new BoundedChannelOptions(opts.ChannelCapacity)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });

        services.AddSingleton(channel);
        services.AddSingleton<ILogAiClient>(sp =>
            new LogAiClient(sp.GetRequiredService<Channel<CreateLogRequest>>(), serviceName, environmentName));

        services.AddHttpClient(LogAiDispatcher.HttpClientName, client =>
        {
            client.BaseAddress = new Uri(opts.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);
        });

        services.AddHostedService<LogAiDispatcher>();
        return services;
    }
}