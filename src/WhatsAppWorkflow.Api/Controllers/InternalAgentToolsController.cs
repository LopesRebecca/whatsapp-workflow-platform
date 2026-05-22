using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Api.Controllers;

[ApiController]
[Route("internal/agent/tools")]
[TypeFilter(typeof(InternalAgentKeyEndpointFilter))]
public sealed class InternalAgentToolsController : ControllerBase
{
    [HttpPost("start-flow")]
    public async Task<IActionResult> StartFlow(
        [FromBody] InternalAgentStartFlowRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new StartFlowExecutionCommand(request.FlowId, request.PhoneNumber), cancellationToken);
        return Ok(result);
    }

    [HttpPost("advance-flow")]
    public async Task<IActionResult> AdvanceFlow(
        [FromBody] InternalAgentAdvanceFlowRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AdvanceFlowExecutionCommand(request.FlowExecutionId, request.StepKey, request.Answer), cancellationToken);
        return Ok(result);
    }

    [HttpPost("update-field")]
    public async Task<IActionResult> UpdateField(
        [FromBody] InternalAgentUpdateFieldRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateSubmissionFieldCommand(request.SubmissionId, request.Key, request.Value), cancellationToken);
        return Ok(result);
    }

    [HttpPost("get-submission-status")]
    public async Task<IActionResult> GetSubmissionStatus(
        [FromBody] InternalAgentGetSubmissionStatusRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSubmissionStatusQuery(request.SubmissionId), cancellationToken);
        return Ok(result);
    }

    [HttpPost("request-human-review")]
    public async Task<IActionResult> RequestHumanReview(
        [FromBody] InternalAgentRequestHumanReviewRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RequestHumanReviewCommand(request.FlowExecutionId, request.Reason), cancellationToken);
        return Accepted($"/internal/agent/tools/request-human-review/{request.FlowExecutionId}", result);
    }
}
