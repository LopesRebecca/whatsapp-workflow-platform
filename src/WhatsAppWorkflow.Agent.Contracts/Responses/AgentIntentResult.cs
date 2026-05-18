using WhatsAppWorkflow.Agent.Contracts.Enums;

namespace WhatsAppWorkflow.Agent.Contracts.Responses;

public sealed record AgentIntentResult(
    AgentIntentType IntentType,
    AgentDecisionType DecisionType,
    AgentConfidenceLevel ConfidenceLevel,
    string Reason);
