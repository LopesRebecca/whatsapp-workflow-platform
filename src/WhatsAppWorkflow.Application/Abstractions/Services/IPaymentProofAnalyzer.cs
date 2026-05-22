using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface IPaymentProofAnalyzer
{
    Task<PaymentProofAnalysisResult> AnalyzeAsync(Attachment attachment, CancellationToken cancellationToken);
}
