using System.Diagnostics;

namespace OpsMind.Ai.Application.Services;

public static class OrderTriageTelemetry
{
    public const string SourceName = "OpsMind.Ai.OrderTriage";

    public static readonly ActivitySource ActivitySource = new(SourceName);
}
