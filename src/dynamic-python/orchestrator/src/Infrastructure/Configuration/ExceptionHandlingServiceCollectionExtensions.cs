using Microsoft.AspNetCore.Builder;
using Sandbox.Orchestrator.Infrastructure.Middleware;

namespace Sandbox.Orchestrator.Infrastructure.Configuration;

public static class ExceptionHandlingServiceCollectionExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionHandlingMiddleware>();
}
