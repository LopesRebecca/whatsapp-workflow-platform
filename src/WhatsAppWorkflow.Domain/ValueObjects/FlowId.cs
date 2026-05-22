namespace WhatsAppWorkflow.Domain;

public readonly record struct FlowId(Guid Value)
{
    public static FlowId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
