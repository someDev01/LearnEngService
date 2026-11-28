using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Common.Llm;
using Application.Interfaces.Clients.Llm;
using Domain.Model.Common;
using Infrastructure.Dtos;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services.Llm.OpenAiCompatible;

public  abstract class OpenAiCompatibleLlmClient(
    HttpClient client, 
    ILogger<OpenAiCompatibleLlmClient> logger): ILlmClient
{
    public  abstract LlmProvider Provider { get; }
    public async Task<Result<string?>> SendAsync(string prompt, string model, CancellationToken cancellationToken)
    {
        try
        {
            var uri = "chat/completions";
            var body = new
            {
                model,
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                },
            };

            var response = await client.PostAsJsonAsync(uri, body, cancellationToken);

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                logger.LogError($"Количество запросов к серверу ограничено. {response.StatusCode}");
                return Result<string?>.Failure("Количество запросов к серверу ограничено. Попробуйте позже");
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogError($"Не удалось выполнить запрос к сервису. {response.StatusCode}");
                return Result<string?>.Failure("Не удалось выполнить запрос к сервису. Попробуйте еще раз");
            }
        
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var parsed = JsonSerializer.Deserialize<LlmResponse>(json);
            var content = parsed?.choices[0].message.content.Trim();

            return Result<string?>.Success(content);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Не удалось связаться с сервисом. Проверьте подключение к сети");
            return Result<string?>.Failure("Не удалось связаться с сервисом. Проверьте подключение к сети");
        }
        catch (TaskCanceledException ex)
        {
            logger.LogError(ex, "Сервис отвечает слишком долго. Попробуйте еще раз");
            return Result<string?>.Failure("Сервис отвечает слишком долго. Попробуйте еще раз");
        }
    }
}