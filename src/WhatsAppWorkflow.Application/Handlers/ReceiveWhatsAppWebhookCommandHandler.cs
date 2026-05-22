using MediatR;
using WhatsAppWorkflow.Agent.Contracts.Requests;
using WhatsAppWorkflow.Agent.Contracts.Tools;
using WhatsAppWorkflow.Domain;
using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Application;

internal sealed class ReceiveWhatsAppWebhookCommandHandler(
    IConversationSessionRepository conversationSessionRepository,
    ICurrentTenantProvider currentTenantProvider,
    IAgentGateway agentGateway,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReceiveWhatsAppWebhookCommand, ReceiveWhatsAppWebhookResult>
{
    public async Task<ReceiveWhatsAppWebhookResult> Handle(ReceiveWhatsAppWebhookCommand request, CancellationToken cancellationToken)
    {
        var tenantId = currentTenantProvider.GetCurrentTenantId() ?? TenantId.New();
        var phoneNumber = new PhoneNumber(request.PhoneNumber);
        var session = await conversationSessionRepository.GetByPhoneNumberAsync(tenantId, phoneNumber, cancellationToken);

        if (session is null)
        {
            session = new ConversationSession(Guid.NewGuid(), tenantId, phoneNumber);
            await conversationSessionRepository.AddAsync(session, cancellationToken);
        }
        else
        {
            session.Touch();
        }

        if (!string.IsNullOrWhiteSpace(request.MessageText))
        {
            await messagePublisher.PublishAsync(
                new AgentInteractionRequestedEvent(
                    session.Id,
                    tenantId.Value,
                    request.MessageText,
                    DateTimeOffset.UtcNow),
                cancellationToken);

            var response = await agentGateway.ProcessMessageAsync(
                new AgentProcessMessageRequest(
                    tenantId.Value,
                    session.Id,
                    flowExecutionId: null,
                    phoneNumber.Value,
                    request.MessageText,
                    AllowedTools,
                    new Dictionary<string, string?>
                    {
                        ["source"] = "whatsapp-webhook"
                    }),
                cancellationToken);

            await messagePublisher.PublishAsync(
                new AgentInteractionCompletedEvent(
                    session.Id,
                    tenantId.Value,
                    response.Intent.IntentType.ToString(),
                    response.ToolDecision.DecisionType.ToString(),
                    response.ReplyMessage,
                    DateTimeOffset.UtcNow),
                cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new ReceiveWhatsAppWebhookResult(session.Id, true, "Webhook accepted.");
    }

    private static readonly string[] AllowedTools =
    [
        AgentToolName.StartFlow.ToString(),
        AgentToolName.AdvanceFlow.ToString(),
        AgentToolName.UpdateField.ToString(),
        AgentToolName.GetSubmissionStatus.ToString(),
        AgentToolName.RequestHumanReview.ToString()
    ];
}
