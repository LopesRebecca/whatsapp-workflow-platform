namespace WhatsAppWorkflow.Agent.Contracts.Enums;

public enum AgentDecisionType
{
    None = 0,
    ReplyOnly = 1,
    CallTool = 2,
    EscalateToHuman = 3,
    Reject = 4
}
