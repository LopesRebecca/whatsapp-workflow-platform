using Microsoft.AspNetCore.Mvc;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Api.Controllers;

[ApiController]
[Route("api/submissions")]
public sealed class SubmissionsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        ICurrentTenantProvider currentTenantProvider,
        ISubmissionRepository submissionRepository,
        CancellationToken cancellationToken)
    {
        var tenantId = currentTenantProvider.GetCurrentTenantId();
        var submissions = await submissionRepository.ListAsync(tenantId, cancellationToken);
        return Ok(submissions);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        ISubmissionRepository submissionRepository,
        CancellationToken cancellationToken)
    {
        var submission = await submissionRepository.GetByIdAsync(new SubmissionId(id), cancellationToken);
        return submission is null ? NotFound() : Ok(submission);
    }
}
