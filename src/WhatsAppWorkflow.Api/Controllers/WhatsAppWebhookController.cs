using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Api.Controllers;

[ApiController]
[Route("api/whatsapp/webhook")]
public sealed class WhatsAppWebhookController : ControllerBase
{
    [HttpGet]
    public IActionResult Verify(IConfiguration configuration)
    {
        var verifyToken = Request.Query["hub.verify_token"].ToString();
        var challenge = Request.Query["hub.challenge"].ToString();
        var expectedVerifyToken = configuration["WhatsApp:VerifyToken"];

        if (!string.IsNullOrWhiteSpace(expectedVerifyToken) && verifyToken == expectedVerifyToken)
        {
            return Ok(challenge);
        }

        return Unauthorized();
    }

    [HttpPost]
    public async Task<IActionResult> Receive(
        [FromBody] ReceiveWhatsAppWebhookCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return Accepted($"/api/conversations/{command.PhoneNumber}", result);
    }
}
