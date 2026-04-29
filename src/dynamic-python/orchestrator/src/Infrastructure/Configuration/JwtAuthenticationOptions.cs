namespace Sandbox.Orchestrator.Infrastructure.Configuration;

public sealed class JwtAuthenticationOptions
{
    public const string SectionName = "Authentication:JwtBearer";

    public string Authority { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public bool RequireHttpsMetadata { get; set; } = true;
}
