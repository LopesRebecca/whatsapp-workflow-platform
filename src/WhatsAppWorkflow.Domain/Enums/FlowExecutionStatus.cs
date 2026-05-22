namespace WhatsAppWorkflow.Domain;

public enum FlowExecutionStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3,
    Failed = 4
}
