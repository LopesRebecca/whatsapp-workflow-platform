namespace WhatsAppWorkflow.Domain;

public enum FlowStepType
{
    Text = 0,
    Select = 1,
    Number = 2,
    Date = 3,
    FileUpload = 4,
    ImageUpload = 5,
    PixProofUpload = 6,
    Confirmation = 7,
    AgentHandoff = 8
}
