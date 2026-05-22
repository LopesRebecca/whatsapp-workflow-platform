using Microsoft.Extensions.Logging;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class StubPixValidationService(ILogger<StubPixValidationService> logger) : IPixValidationService
{
    public Task<PixValidationResult> ValidateAsync(PaymentProofAnalysisResult analysis, CancellationToken cancellationToken)
    {
        var isValid = analysis.Amount.HasValue && !string.IsNullOrWhiteSpace(analysis.PixTransactionId) && analysis.ConfidenceScore >= 0.8m;
        logger.LogInformation("PIX validation executed. Stub service active. Result: {IsValid}", isValid);
        return Task.FromResult(new PixValidationResult(
            isValid,
            isValid ? "PIX proof matched deterministic validation rules." : "Payment proof requires manual review.",
            analysis.PixTransactionId));
    }
}
