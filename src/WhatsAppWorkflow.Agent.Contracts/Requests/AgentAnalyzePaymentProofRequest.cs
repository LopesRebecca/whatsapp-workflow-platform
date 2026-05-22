namespace WhatsAppWorkflow.Agent.Contracts.Requests;

public sealed record AgentAnalyzePaymentProofRequest(
    Guid TenantId,
    Guid SubmissionId,
    Guid AttachmentId,
    string FileName,
    string ContentType,
    string? StorageKey,
    Uri? FileUrl);
