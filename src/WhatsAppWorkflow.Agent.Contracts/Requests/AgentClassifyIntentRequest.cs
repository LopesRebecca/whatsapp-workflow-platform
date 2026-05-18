namespace WhatsAppWorkflow.Agent.Contracts.Requests;

public sealed record AgentClassifyIntentRequest(Guid TenantId, Guid? ConversationSessionId, Guid? FlowExecutionId, string Message);
