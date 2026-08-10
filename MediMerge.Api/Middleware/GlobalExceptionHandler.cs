namespace MediMerge.Api.Middleware;

using System.IO;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        (int statusCode, string title) = exception switch
        {
            FormatException => (StatusCodes.Status400BadRequest, "Invalid laboratory payload"),
            JsonException => (StatusCodes.Status400BadRequest, "Invalid laboratory payload"),
            NotSupportedException => (StatusCodes.Status400BadRequest, "Unsupported laboratory source"),
            InvalidDataException => (StatusCodes.Status400BadRequest, "Invalid laboratory payload"),
            InvalidOperationException => (StatusCodes.Status500InternalServerError, "Processing failed"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing request.");
        }
        else
        {
            logger.LogWarning(exception, "Request failed with handled domain exception.");
        }

        ProblemDetails problem = new()
        {
            Title = title,
            Detail = exception.Message,
            Status = statusCode,
            Type = $"https://httpstatuses.com/{statusCode}"
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}