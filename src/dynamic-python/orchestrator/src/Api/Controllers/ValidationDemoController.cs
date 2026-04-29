using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sandbox.Orchestrator.Application.Transport;
using Sandbox.Orchestrator.Infrastructure;

namespace Sandbox.Orchestrator.Api.Controllers;

[ApiController]
[Route("api/v1/sandbox")]
public sealed class ValidationDemoController : ControllerBase
{
    [HttpPost("validate")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiValidationErrorEnvelope), StatusCodes.Status400BadRequest)]
    public IActionResult Validate([FromBody] ValidationDemoRequest request)
    {
        return Ok(new { message = request.Message });
    }
}
