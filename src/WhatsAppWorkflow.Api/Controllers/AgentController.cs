using Microsoft.AspNetCore.Mvc;
using WhatsAppWorkflow.Agent.Contracts.Requests;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Api.Controllers;

[ApiController]
[Route("api/agent")]
public sealed class AgentController : ControllerBase
{
    [HttpPost("intent/preview")]
    public async Task<IActionResult> PreviewIntent(
        [FromBody] AgentClassifyIntentRequest request,
        IAgentGateway agentGateway,
        CancellationToken cancellationToken)
    {
        var result = await agentGateway.ClassifyIntentAsync(request, cancellationToken);
        return Ok(result);
    }
}
