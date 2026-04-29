using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Sandbox.Orchestrator.Infrastructure.Configuration;

public static class AuthenticationServiceCollectionExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtAuthenticationOptions>(configuration.GetSection(JwtAuthenticationOptions.SectionName));

        var section = configuration.GetSection(JwtAuthenticationOptions.SectionName);
        var authority = section["Authority"] ?? string.Empty;
        var audience = section["Audience"] ?? string.Empty;
        var requireHttpsMetadata = section.GetValue("RequireHttpsMetadata", true);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.RequireHttpsMetadata = requireHttpsMetadata;

                var validIssuer = string.IsNullOrEmpty(authority) ? null : authority.TrimEnd('/');
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = !string.IsNullOrEmpty(authority),
                    ValidateAudience = !string.IsNullOrEmpty(audience),
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = validIssuer,
                    ValidAudience = string.IsNullOrEmpty(audience) ? null : audience,
                    ClockSkew = TimeSpan.FromMinutes(2),
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        var envelope = new ApiErrorEnvelope(
                            context.HttpContext.TraceIdentifier,
                            ErrorCodes.Unauthorized,
                            "Authentication required. Provide a valid JWT bearer token.");
                        return context.Response.WriteAsync(JsonSerializer.Serialize(envelope));
                    },
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        var envelope = new ApiErrorEnvelope(
                            context.HttpContext.TraceIdentifier,
                            ErrorCodes.Forbidden,
                            "Insufficient permissions to access this resource.");
                        return context.Response.WriteAsync(JsonSerializer.Serialize(envelope));
                    },
                };
            });

        return services;
    }
}
