using System.Text.Json.Serialization;

namespace Sandbox.Orchestrator.Infrastructure;

public sealed class ApiErrorEnvelope
{
    [JsonPropertyName("traceId")]
    public string TraceId { get; }

    [JsonPropertyName("errorCode")]
    public string ErrorCode { get; }

    [JsonPropertyName("message")]
    public string Message { get; }

    public ApiErrorEnvelope(string traceId, string errorCode, string message)
    {
        TraceId = traceId ?? string.Empty;
        ErrorCode = errorCode ?? string.Empty;
        Message = message ?? string.Empty;
    }
}
