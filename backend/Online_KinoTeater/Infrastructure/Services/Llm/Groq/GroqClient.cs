using Application.Common.Llm;
using Infrastructure.Services.Llm.OpenAiCompatible;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services.Llm.Groq;

public class GroqClient(HttpClient client, ILogger<OpenAiCompatibleLlmClient> logger) : OpenAiCompatibleLlmClient(client, logger)
{
    public override LlmProvider Provider => LlmProvider.Groq;
}
