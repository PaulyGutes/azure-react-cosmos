using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Sandbox.Orchestrator.Tests;

public sealed class ValidationPipelineTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ValidationPipelineTests(WebApplicationFactory<Program> factory)
    {
        _client = factory
            .WithWebHostBuilder(b => b.UseEnvironment("Testing"))
            .CreateClient();
    }

    [Fact]
    public async Task Invalid_Body_Returns_400_ApiValidationErrorEnvelope()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/sandbox/validate",
            new { message = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var root = doc.RootElement;
        Assert.True(root.TryGetProperty("traceId", out _));
        Assert.Equal("VALIDATION_FAILED", root.GetProperty("errorCode").GetString());
        Assert.True(root.TryGetProperty("message", out _));
        var errors = root.GetProperty("errors");
        Assert.True(errors.TryGetProperty("message", out var msg) || errors.TryGetProperty("Message", out msg));
    }
}
