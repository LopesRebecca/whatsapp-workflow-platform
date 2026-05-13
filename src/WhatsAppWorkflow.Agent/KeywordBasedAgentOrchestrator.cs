using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Agent;

public sealed class KeywordBasedAgentOrchestrator : IAgentOrchestrator
{
    private static readonly string[] SafeTools =
    [
        "conversation.reply.preview",
        "conversation.handoff.request",
        "flow.read.context"
    ];

    public Task<AgentIntentPreviewResult> PreviewIntentAsync(string input, CancellationToken cancellationToken)
    {
        var normalized = input.Trim().ToLowerInvariant();

        if (normalized.Contains("humano") || normalized.Contains("atendente"))
        {
            return Task.FromResult(new AgentIntentPreviewResult(
                AgentIntentType.HandoffRequest,
                "The message suggests a handoff request. The agent can only request handoff and cannot change critical records directly.",
                SafeTools));
        }

        if (normalized.Contains("status") || normalized.Contains("pagamento"))
        {
            return Task.FromResult(new AgentIntentPreviewResult(
                AgentIntentType.StatusInquiry,
                "The message looks like a status inquiry. Only read-only tools are enabled for the agent.",
                SafeTools));
        }

        if (normalized.Contains("oi") || normalized.Contains("olá") || normalized.Contains("ola"))
        {
            return Task.FromResult(new AgentIntentPreviewResult(
                AgentIntentType.SmallTalk,
                "Greeting detected. The agent should keep the interaction constrained to safe messaging tools.",
                SafeTools));
        }

        return Task.FromResult(new AgentIntentPreviewResult(
            AgentIntentType.DataCollection,
            "Defaulting to data collection. The agent remains constrained to tool-based operations.",
            SafeTools));
    }

    public Task<AgentIntentPreviewResult> RegisterInteractionAsync(Guid flowExecutionId, string input, CancellationToken cancellationToken)
    {
        return PreviewIntentAsync(input, cancellationToken);
    }
}
