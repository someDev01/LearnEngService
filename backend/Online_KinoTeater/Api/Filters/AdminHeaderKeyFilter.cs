using Application.Common.HeaderKey;
using Application.Configs.Admin;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;

namespace Api.Filters;

public class AdminHeaderKeyFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var config = context.HttpContext.RequestServices
            .GetRequiredService<IOptions<AdminSettings>>().Value;

        var headerName = HeaderExtensions.ToKebabCaseHeaderName(nameof(config.XAdminKey));

        if (!context.HttpContext.Request.Headers.ContainsKey(headerName))
            return Results.Forbid();

        return await next(context);
    }
}
