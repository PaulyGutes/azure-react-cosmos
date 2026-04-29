using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Sandbox.Orchestrator.Infrastructure.HealthChecks;

public static class HealthReportJsonWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public static Task WriteLivenessAsync(HttpContext httpContext, HealthReport report)
    {
        httpContext.Response.ContentType = "application/json; charset=utf-8";
        var body = new
        {
            status = report.Status.ToString(),
            duration = FormatDuration(report.TotalDuration)
        };
        return httpContext.Response.WriteAsJsonAsync(body, JsonOptions);
    }

    public static Task WriteReadinessAsync(HttpContext httpContext, HealthReport report)
    {
        httpContext.Response.ContentType = "application/json; charset=utf-8";
        var checks = report.Entries.ToDictionary(
            static e => e.Key,
            static e => new HealthCheckEntryDto(
                e.Value.Status.ToString(),
                string.IsNullOrEmpty(e.Value.Description) ? null : e.Value.Description,
                e.Value.Duration));
        var body = new ReadinessResponseDto(
            report.Status.ToString(),
            FormatDuration(report.TotalDuration),
            checks);
        return httpContext.Response.WriteAsJsonAsync(body, JsonOptions);
    }

    private static string FormatDuration(TimeSpan d) =>
        d.ToString(@"hh\:mm\:ss\.fffffff", CultureInfo.InvariantCulture);

    private sealed record HealthCheckEntryDto(string Status, string? Description, TimeSpan Duration);

    private sealed record ReadinessResponseDto(string Status, string Duration, Dictionary<string, HealthCheckEntryDto> Checks);
}
