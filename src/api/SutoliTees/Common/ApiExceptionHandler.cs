using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SutoliTees.Common;

/// <summary>
/// Turns every unhandled failure into the one error shape, with one of the five statuses
/// instructions.md §Build item 8 allows. A stack trace never reaches the client and a request
/// never crashes.
/// </summary>
public sealed class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, body) = exception switch
        {
            ApiException api => (api.Status, new ApiErrorResponse(api.Fields)),

            // §Build item 8 allows 409 and forbids a crash. A database failure is a 500 with the
            // same shape — the client gets a structured answer, not a stack trace.
            _ => (StatusCodes.Status500InternalServerError, ApiErrorResponse.Of(
                new ApiErrorField("request", "unexpected", "The request could not be served."))),
        };

        if (status >= StatusCodes.Status500InternalServerError)
        {
            // §Build item 11: logs never hold passwords, tokens or personal data. Only the
            // exception type and the trace identifier are written — never the request body.
            _logger.LogError(
                exception,
                "Unhandled {ExceptionType} on {Method} {Path} (trace {TraceId}).",
                exception.GetType().Name,
                httpContext.Request.Method,
                httpContext.Request.Path,
                httpContext.TraceIdentifier);
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(body, cancellationToken);
        return true;
    }
}

/// <summary>
/// Writes the same shape for a status the pipeline produced without an exception — a 404 from
/// an unmapped route, a 401 from a missing token once sign-in is connected.
/// </summary>
public static class ApiStatusCodeHandler
{
    public static async Task WriteAsync(StatusCodeContext context)
    {
        var http = context.HttpContext;
        var status = http.Response.StatusCode;

        var (field, code, message) = status switch
        {
            StatusCodes.Status401Unauthorized => ("authorization", "unauthenticated", "Sign in to continue."),
            StatusCodes.Status403Forbidden => ("authorization", "forbidden", "This action is not allowed for your role."),
            StatusCodes.Status404NotFound => ("path", "not_found", "No route matches this request."),
            StatusCodes.Status409Conflict => ("request", "conflict", "The request conflicts with the current state."),
            _ => ("request", "unexpected", "The request could not be served."),
        };

        http.Response.ContentType = "application/json";
        await http.Response.WriteAsJsonAsync(ApiErrorResponse.Of(new ApiErrorField(field, code, message)));
    }
}

/// <summary>
/// Makes the framework's automatic 400 answer the project's 422 instead, in the same shape.
/// §Build item 8 names 422 as the status for invalid input and requires it to name the bad
/// fields; ASP.NET Core's default is 400 with a ProblemDetails body.
/// </summary>
public static class ApiBehaviorOptionsSetup
{
    public static void UseApiErrorContract(ApiBehaviorOptions options)
    {
        options.SuppressModelStateInvalidFilter = true;
    }
}
