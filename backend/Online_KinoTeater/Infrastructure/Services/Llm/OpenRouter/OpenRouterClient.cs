using Application.Common.Llm;
using Infrastructure.Services.Llm.OpenAiCompatible;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services.Llm.OpenRouter;

public class OpenRouterClient(HttpClient client, ILogger<OpenRouterClient> logger): OpenAiCompatibleLlmClient(client, logger)
{
    public override LlmProvider Provider => LlmProvider.OpenRouter;
}