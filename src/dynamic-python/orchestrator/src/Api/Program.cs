// Composition root: mirrors src/api/Program.cs patterns (WO-1). No Cosmos DB — no data repositories.
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Sandbox.Orchestrator.Infrastructure.Configuration;
using Sandbox.Orchestrator.Infrastructure.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets(typeof(Program).Assembly, optional: true);
}

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddFluentValidationPipeline();
builder.Services.AddApplicationHealthChecks(builder.Configuration, builder.Environment);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseGlobalExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

var healthStatusMap = new Dictionary<HealthStatus, int>
{
    [HealthStatus.Healthy] = StatusCodes.Status200OK,
    [HealthStatus.Degraded] = StatusCodes.Status503ServiceUnavailable,
    [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
};

app.MapGet("/health", () => Results.Ok()).AllowAnonymous();
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains(ApplicationHealthTags.Live),
    ResponseWriter = HealthReportJsonWriter.WriteLivenessAsync,
    ResultStatusCodes = healthStatusMap,
}).AllowAnonymous();
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = r => r.Tags.Contains(ApplicationHealthTags.Ready),
    ResponseWriter = HealthReportJsonWriter.WriteReadinessAsync,
    ResultStatusCodes = healthStatusMap,
}).AllowAnonymous();

app.MapGet("/", () => Results.Ok("OK")).AllowAnonymous();

app.MapControllers();

app.Run();

public partial class Program { }
