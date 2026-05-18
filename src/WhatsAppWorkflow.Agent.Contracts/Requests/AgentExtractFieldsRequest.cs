namespace WhatsAppWorkflow.Agent.Contracts.Requests;

public sealed record AgentExtractFieldsRequest(Guid TenantId, Guid? FlowExecutionId, string Message, IReadOnlyCollection<string> ExpectedFields);
