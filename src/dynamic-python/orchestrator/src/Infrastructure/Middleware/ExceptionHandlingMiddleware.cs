using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Sandbox.Orchestrator.Infrastructure.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
    };

    private const string GenericErrorMessage = "An unexpected error occurred. Use the trace ID for support.";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex).ConfigureAwait(false);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogWarning(
                exception,
                "Exception after response started; cannot write error envelope. TraceId={TraceId}",
                context.TraceIdentifier);
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception).Throw();
        }

        var traceId = context.TraceIdentifier;
        var (statusCode, errorCode, message) = MapException(exception);

        _logger.LogError(
            exception,
            "Unhandled exception: {ExceptionType}, TraceId={TraceId}, ErrorCode={ErrorCode}",
            exception.GetType().Name,
            traceId,
            errorCode);

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var envelope = new ApiErrorEnvelope(traceId, errorCode, message);
        var json = JsonSerializer.Serialize(envelope, JsonOptions);
        await context.Response.WriteAsync(json).ConfigureAwait(false);
    }

    private static (HttpStatusCode statusCode, string errorCode, string message) MapException(Exception exception)
    {
        return exception switch
        {
            KeyNotFoundException ex => (HttpStatusCode.NotFound, ErrorCodes.NotFound, ex.Message),
            ArgumentNullException ex => (HttpStatusCode.BadRequest, ErrorCodes.BadRequest, ex.Message ?? "A required value was missing."),
            ArgumentException ex => (HttpStatusCode.BadRequest, ErrorCodes.BadRequest, string.IsNullOrEmpty(ex.Message) ? "Invalid request." : ex.Message),
            InvalidOperationException ex => (HttpStatusCode.UnprocessableEntity, ErrorCodes.UnprocessableEntity, ex.Message),
            TimeoutException => (HttpStatusCode.ServiceUnavailable, ErrorCodes.ServiceUnavailable, "The operation timed out. Please try again."),
            HttpRequestException => (HttpStatusCode.ServiceUnavailable, ErrorCodes.ServiceUnavailable, "A dependency is temporarily unavailable. Please try again."),
            OperationCanceledException => (HttpStatusCode.ServiceUnavailable, ErrorCodes.ServiceUnavailable, "The request was cancelled or timed out."),
            _ => (HttpStatusCode.InternalServerError, ErrorCodes.InternalServerError, GenericErrorMessage)
        };
    }
}
