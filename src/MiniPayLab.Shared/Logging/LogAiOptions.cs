namespace MiniPayLab.Shared.Logging;

public sealed class LogAiOptions
{
    public const string SectionName = "LogAi";

    public string BaseUrl { get; set; } = "http://localhost:5050";
    public bool Enabled { get; set; } = true;
    public int ChannelCapacity { get; set; } = 1000;
    public int TimeoutSeconds { get; set; } = 3;
}
