namespace WhatsAppWorkflow.Application;

public sealed record RequestHumanReviewResult(Guid FlowExecutionId, string ReviewStatus, string? Reason);
