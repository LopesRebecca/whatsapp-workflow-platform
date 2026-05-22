using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record FlowStepDefinitionModel(int Order, string Key, string Prompt, FlowStepType Type, bool IsRequired);
