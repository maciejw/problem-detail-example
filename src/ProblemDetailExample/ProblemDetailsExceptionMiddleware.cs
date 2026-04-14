using Microsoft.AspNetCore.Http;

namespace ProblemDetailExample;

public sealed class ProblemDetailsExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ProblemDetailsExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext, IProblemDetailsService problemDetailsService)
    {
        try
        {
            await _next(httpContext);
        }
        catch (OrderValidationException exception)
        {
            await WriteProblemDetailsAsync(httpContext, problemDetailsService, exception.ProblemDetails, exception);
        }
        catch (OrderBusinessRuleException exception)
        {
            await WriteProblemDetailsAsync(httpContext, problemDetailsService, exception.ProblemDetails, exception);
        }
    }

    private static async Task WriteProblemDetailsAsync(
        HttpContext httpContext,
        IProblemDetailsService problemDetailsService,
        Microsoft.AspNetCore.Mvc.ProblemDetails problemDetails,
        Exception exception)
    {
        if (httpContext.Response.HasStarted)
        {
            throw exception;
        }

        httpContext.Response.Clear();
        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }
}
