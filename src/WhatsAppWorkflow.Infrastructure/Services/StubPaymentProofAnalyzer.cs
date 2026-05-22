using Microsoft.Extensions.Logging;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class StubPaymentProofAnalyzer(ILogger<StubPaymentProofAnalyzer> logger) : IPaymentProofAnalyzer
{
    public Task<PaymentProofAnalysisResult> AnalyzeAsync(Attachment attachment, CancellationToken cancellationToken)
    {
        logger.LogInformation("Analyzing attachment {AttachmentId}. Stub payment proof analyzer active.", attachment.Id);
        var isPixProof = attachment.AttachmentType == AttachmentType.PixProof;
        return Task.FromResult(new PaymentProofAnalysisResult(
            isPixProof ? 150m : null,
            "BRL",
            isPixProof ? $"pix-{attachment.Id:N}" : null,
            isPixProof ? 0.89m : 0.12m));
    }
}
