using Microsoft.AspNetCore.Mvc;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Api.Controllers;

[ApiController]
[Route("api/conversations")]
public sealed class ConversationsController : ControllerBase
{
    [HttpGet("{phoneNumber}")]
    public async Task<IActionResult> GetByPhoneNumber(
        string phoneNumber,
        ICurrentTenantProvider currentTenantProvider,
        IConversationSessionRepository conversationRepository,
        CancellationToken cancellationToken)
    {
        var tenantId = currentTenantProvider.GetCurrentTenantId();
        var conversation = await conversationRepository.GetByPhoneNumberAsync(tenantId, new PhoneNumber(phoneNumber), cancellationToken);
        return conversation is null ? NotFound() : Ok(conversation);
    }
}
