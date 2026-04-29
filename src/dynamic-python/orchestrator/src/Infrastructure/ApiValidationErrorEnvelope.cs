using System.Text.Json.Serialization;

namespace Sandbox.Orchestrator.Infrastructure;

public sealed class ApiValidationErrorEnvelope
{
    [JsonPropertyName("traceId")]
    public string TraceId { get; }

    [JsonPropertyName("errorCode")]
    public string ErrorCode { get; }

    [JsonPropertyName("message")]
    public string Message { get; }

    [JsonPropertyName("errors")]
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ApiValidationErrorEnvelope(
        string traceId,
        string errorCode,
        string message,
        IReadOnlyDictionary<string, string[]> errors)
    {
        TraceId = traceId ?? string.Empty;
        ErrorCode = errorCode ?? string.Empty;
        Message = message ?? string.Empty;
        Errors = errors ?? new Dictionary<string, string[]>();
    }
}
