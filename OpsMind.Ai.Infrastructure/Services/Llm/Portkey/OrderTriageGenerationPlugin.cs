using Microsoft.SemanticKernel;
using OpsMind.Ai.Application.Config;

namespace OpsMind.Ai.Infrastructure.Services.Llm.Portkey;

internal sealed class OrderTriageGenerationPlugin
{
    public const string PluginName = "order_triage";
    public const string DraftFunctionName = "draft_customer_reply";
    public const string EscalationFunctionName = "prepare_escalation";

    private readonly Func<string, string, string, Task<string>> _completeStructuredPrompt;

    public OrderTriageGenerationPlugin(
        Func<string, string, string, Task<string>> completeStructuredPrompt)
    {
        _completeStructuredPrompt = completeStructuredPrompt;
    }

    [KernelFunction(DraftFunctionName)]
    public Task<string> DraftCustomerReplyAsync(string orderJson) =>
        _completeStructuredPrompt(
            OrderTriageConfig.DraftSystemPrompt,
            orderJson,
            OrderTriageConfig.DraftResponseStructure);

    [KernelFunction(EscalationFunctionName)]
    public Task<string> PrepareEscalationAsync(string orderJson) =>
        _completeStructuredPrompt(
            OrderTriageConfig.EscalationSystemPrompt,
            orderJson,
            OrderTriageConfig.EscalationResponseStructure);
}
