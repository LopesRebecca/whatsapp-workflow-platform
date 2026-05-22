using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Api.Controllers;

[ApiController]
[Route("api/flows")]
public sealed class FlowsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateFlowCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return Created($"/api/flows/{result.Id}", result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        IFlowRepository flowRepository,
        CancellationToken cancellationToken)
    {
        var flow = await flowRepository.GetByIdAsync(new FlowId(id), cancellationToken);
        return flow is null ? NotFound() : Ok(flow);
    }

    [HttpPost("{id:guid}/versions/{versionId:guid}/publish")]
    public async Task<IActionResult> PublishVersion(
        Guid id,
        Guid versionId,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new PublishFlowVersionCommand(id, versionId), cancellationToken);
        return Ok(result);
    }
}
