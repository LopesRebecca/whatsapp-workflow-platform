namespace WhatsAppWorkflow.Application;

public interface IPixValidationService
{
    Task<PixValidationResult> ValidateAsync(PaymentProofAnalysisResult analysis, CancellationToken cancellationToken);
}
