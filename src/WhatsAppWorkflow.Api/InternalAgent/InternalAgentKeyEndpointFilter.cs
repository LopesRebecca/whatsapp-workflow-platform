using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using WhatsAppWorkflow.Infrastructure;

internal sealed class InternalAgentKeyEndpointFilter(IOptions<InternalAgentOptions> options) : IEndpointFilter, IAsyncActionFilter
{
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var expectedApiKey = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(expectedApiKey))
        {
            return ValueTask.FromResult<object?>(TypedResults.Problem("InternalAgent:ApiKey is not configured.", statusCode: StatusCodes.Status500InternalServerError));
        }

        var providedApiKey = context.HttpContext.Request.Headers["X-Internal-Agent-Key"].ToString();
        if (!string.Equals(providedApiKey, expectedApiKey, StringComparison.Ordinal))
        {
            return ValueTask.FromResult<object?>(TypedResults.Unauthorized());
        }

        return next(context);
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var expectedApiKey = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(expectedApiKey))
        {
            context.Result = new ObjectResult("InternalAgent:ApiKey is not configured.")
            {
                StatusCode = StatusCodes.Status500InternalServerError,
            };
            return;
        }

        var providedApiKey = context.HttpContext.Request.Headers["X-Internal-Agent-Key"].ToString();
        if (!string.Equals(providedApiKey, expectedApiKey, StringComparison.Ordinal))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        await next();
    }
}
