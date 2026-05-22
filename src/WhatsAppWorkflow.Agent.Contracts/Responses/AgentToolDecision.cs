using WhatsAppWorkflow.Agent.Contracts.Enums;

namespace WhatsAppWorkflow.Agent.Contracts.Responses;

public sealed record AgentToolDecision(AgentDecisionType DecisionType, string? Reason);
