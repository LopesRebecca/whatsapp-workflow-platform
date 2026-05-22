namespace WhatsAppWorkflow.Domain;

public enum PaymentValidationStatus
{
    Pending = 0,
    Valid = 1,
    Invalid = 2,
    ManualReview = 3
}
