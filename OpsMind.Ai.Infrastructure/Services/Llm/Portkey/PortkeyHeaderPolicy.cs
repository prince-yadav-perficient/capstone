using System.ClientModel.Primitives;

namespace OpsMind.Ai.Infrastructure.Services.Llm.Portkey;

public sealed class PortkeyHeaderPolicy : PipelinePolicy
{
    private readonly string _apiKey;
    public PortkeyHeaderPolicy(string apiKey)
    {
        _apiKey = apiKey;
    }

    public override void Process(
        PipelineMessage message,
        IReadOnlyList<PipelinePolicy> pipeline,
        int index)
    {
        message.Request.Headers.Set("x-portkey-api-key", _apiKey);
        if (index < pipeline.Count)
            pipeline[index].Process(message, pipeline, index + 1);
    }

    public override async ValueTask ProcessAsync(
        PipelineMessage message,
        IReadOnlyList<PipelinePolicy> pipeline,
        int index)
    {
        message.Request.Headers.Set("x-portkey-api-key", _apiKey);
        if (index < pipeline.Count)
            await pipeline[index].ProcessAsync(message, pipeline, index + 1);
    }
}