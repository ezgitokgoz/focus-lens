using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;

namespace StudyLens.Api.Middleware;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlerMiddleware> logger,
        IHostEnvironment env)
    {
        _next  = next;
        _logger = logger;
        _env   = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception on {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await HandleAsync(context, ex);
        }
    }

    private Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, title) = exception switch
        {
            ArgumentNullException  => (HttpStatusCode.BadRequest,   "Bad Request"),
            ArgumentException      => (HttpStatusCode.BadRequest,   "Bad Request"),
            KeyNotFoundException   => (HttpStatusCode.NotFound,     "Not Found"),
            UnauthorizedAccessException
                                   => (HttpStatusCode.Unauthorized, "Unauthorized"),
            _                      => (HttpStatusCode.InternalServerError, "An unexpected error occurred")
        };

        var problem = new ProblemDetails
        {
            Type     = $"https://httpstatuses.com/{(int)status}",
            Title    = title,
            Status   = (int)status,
            Detail   = _env.IsDevelopment() ? exception.ToString() : exception.Message,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode  = (int)status;

        return context.Response.WriteAsJsonAsync(problem);
    }
}
