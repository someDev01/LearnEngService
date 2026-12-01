using System.Net.Mail;

namespace Api.Middlewares;

public class ExceptionsMiddleware(
    RequestDelegate next,
    ILogger<ExceptionsMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BadHttpRequestException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            logger.LogError(ex, "Ошибка, передан неккоректный формат данных");
            
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Invalid Request format",
                message = "Ошибка, передан неккоректный формат данных"
            });
        }
        catch (SmtpException ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            logger.LogError(ex, "Почта не доступна или была удалена");
            
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Mail unavailable",
                message = "Почта не доступна или была удалена"
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            logger.LogError(ex, "Недостаточно прав для доступа к ресурсу");
            
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "Недостаточно прав для доступа к ресурсу"
            });
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            logger.LogError(ex, "Внутренняя ошибка сервера");
            
            await context.Response.WriteAsJsonAsync(new
            {

                error = "Internal server error",
                message = "Внутренняя ошибка сервера"
            });
        }
    }
}
