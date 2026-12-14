using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using OpenAI;
using OpsMind.Ai.Domain.Tools;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Models.DTO;
using System.ClientModel;
using System.ClientModel.Primitives;
using OpenAI.Chat;
using OpsMind.Ai.Application.Config;

namespace OpsMind.Ai.Infrastructure.Services.Llm.Portkey
{
    public class PortkeyLlmClient : ILlmClient
    {
        private Kernel _kernel = null!;
        private Kernel _triageKernel = null!;
        private IChatCompletionService _chatService = null!;
        private OpenAIPromptExecutionSettings _settings = null!;

        public PortkeyLlmClient(
            IOptions<PortKeyOptions> options,
            IServiceProvider serviceProvider
            )
        {
            PortKeyOptions opt = options.Value;
            initilize(opt, serviceProvider);

        }



        private void initilize(PortKeyOptions opt, IServiceProvider sp)
        {
            var clientOption = new OpenAIClientOptions
            {
                Endpoint = new Uri(opt.BaseUrl),
            };

            clientOption.AddPolicy(
                new PortkeyHeaderPolicy(opt.ApiKey),
                PipelinePosition.PerCall);

            var openAiClient = new OpenAIClient(
                new ApiKeyCredential("dummy"),
                clientOption);

            var builder = Kernel.CreateBuilder();

            builder.AddOpenAIChatCompletion(
                modelId: opt.Model,
                openAIClient: openAiClient);

            _kernel = builder.Build();

            foreach (var tool in ToolRegistry.ResolveAll(sp))
            {
                _kernel.Plugins.AddFromObject(tool, pluginName: tool.Name);
            }

            var triageKernelBuilder = Kernel.CreateBuilder();
            _triageKernel = triageKernelBuilder.Build();
            _triageKernel.Plugins.AddFromObject(
                new OrderTriageGenerationPlugin(CompleteStructuredPromptAsync),
                pluginName: OrderTriageGenerationPlugin.PluginName);

            _chatService = _kernel.GetRequiredService<IChatCompletionService>();


            _settings = new OpenAIPromptExecutionSettings
            {
                ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
                Temperature = opt.Temperature,
                MaxTokens = opt.MaxTokens,
                // ResponseFormat = ResponseFormat.BuildStructuredResponseFormat()
            };
        }

        public void BuildStructuredResponseFormat(string responseFormat)
        {
            _settings.ResponseFormat =ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "AiResponse",
                jsonSchema: BinaryData.FromString(responseFormat),
                jsonSchemaIsStrict: true,
                jsonSchemaFormatDescription: null);
        }
        public async Task<string> CompleteAsync(string Prompt)
        {
            var history = new ChatHistory();
            history.AddUserMessage(Prompt);

            var response = await _chatService.GetChatMessageContentAsync(history, _settings);

            return response.Content ?? "";
        }

        private ChatHistory BuildChatHistory(IReadOnlyList<ChatTurn> conversation)
        {
            var history = new ChatHistory();
            foreach (var turn in conversation)
            {
                switch (turn.Role.ToLower())
                {
                    case Roles.User:
                        history.AddUserMessage(turn.Content);
                        break;
                    case Roles.Assistant:
                        history.AddAssistantMessage(turn.Content);
                        break;
                    case Roles.System:
                        history.AddSystemMessage(turn.Content);
                        break;
                }
            }
            return history;
        }

        public async Task<string> CompleteChatAsync(IReadOnlyList<ChatTurn> conversation)
        {
            var history = BuildChatHistory(conversation);

            var res = await _chatService.GetChatMessageContentAsync(history, _settings, _kernel);

            return res.Content ?? "";
        }

        public async Task<string> InvokeTriageFunctionAsync(
            string functionName,
            string orderJson,
            CancellationToken cancellationToken = default)
        {
            if (functionName is not OrderTriageGenerationPlugin.DraftFunctionName
                and not OrderTriageGenerationPlugin.EscalationFunctionName)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(functionName),
                    functionName,
                    "Unsupported order-triage function.");
            }

            var function = _triageKernel.Plugins.GetFunction(
                OrderTriageGenerationPlugin.PluginName,
                functionName);
            var arguments = new KernelArguments
            {
                ["orderJson"] = orderJson
            };
            var result = await _triageKernel.InvokeAsync(
                function,
                arguments,
                cancellationToken: cancellationToken);

            return result.GetValue<string>()
                ?? throw new InvalidOperationException("The order-triage function returned no content.");
        }

        private async Task<string> CompleteStructuredPromptAsync(
            string systemPrompt,
            string userPrompt,
            string responseStructure)
        {
            var history = new ChatHistory();
            history.AddSystemMessage(systemPrompt);
            history.AddUserMessage(userPrompt);

            var settings = new OpenAIPromptExecutionSettings
            {
                Temperature = _settings.Temperature,
                MaxTokens = _settings.MaxTokens,
                ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                    jsonSchemaFormatName: "OrderTriageResponse",
                    jsonSchema: BinaryData.FromString(responseStructure),
                    jsonSchemaIsStrict: true,
                    jsonSchemaFormatDescription: null)
            };

            var response = await _chatService.GetChatMessageContentAsync(history, settings);
            return response.Content ?? string.Empty;
        }

        public async IAsyncEnumerable<ChatStreamChunk> StreamChatAsync(IReadOnlyList<ChatTurn> conversation)
        {
            var history = BuildChatHistory(conversation);

            await foreach (var chunk in _chatService.GetStreamingChatMessageContentsAsync(history, _settings, _kernel))
            {
                if (!string.IsNullOrEmpty(chunk.Content))
                {
                    yield return new ChatStreamChunk
                    {
                        delta = chunk.Content,
                        isComplete = false
                    };
                }
            }

            yield return new ChatStreamChunk
            {
                delta = null,
                isComplete = true
            };

        }

    }
}
