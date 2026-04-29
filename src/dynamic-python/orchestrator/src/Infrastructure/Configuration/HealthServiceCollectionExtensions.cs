using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Sandbox.Orchestrator.Infrastructure.HealthChecks;

namespace Sandbox.Orchestrator.Infrastructure.Configuration;

public static class HealthServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationHealthChecks(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(environment);
        // No database (WO-1); readiness uses a static healthy check when no external deps.
        services.AddHealthChecks()
            .AddCheck("liveness", () => HealthCheckResult.Healthy(), tags: [ApplicationHealthTags.Live])
            .AddCheck(
                "dependencies",
                () => HealthCheckResult.Healthy("No application database; orchestrator infrastructure to be added in later work orders."),
                tags: [ApplicationHealthTags.Ready]);

        return services;
    }
}
