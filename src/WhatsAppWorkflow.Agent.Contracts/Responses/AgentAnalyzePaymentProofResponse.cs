using WhatsAppWorkflow.Agent.Contracts.Enums;

namespace WhatsAppWorkflow.Agent.Contracts.Responses;

public sealed record AgentAnalyzePaymentProofResponse(
    bool IsPaymentProof,
    decimal? Amount,
    string Currency,
    string? PixTransactionId,
    AgentConfidenceLevel ConfidenceLevel,
    string? Reason);
