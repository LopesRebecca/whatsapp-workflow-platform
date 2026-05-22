using System.Collections.ObjectModel;

namespace WhatsAppWorkflow.Agent.Contracts.Tools;

public sealed record AgentToolCall
{
    public AgentToolCall(AgentToolName name, IReadOnlyDictionary<string, string?>? arguments = null)
    {
        Name = name;
        Arguments = arguments is null
            ? EmptyArguments
            : new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>(arguments));
    }

    private static readonly IReadOnlyDictionary<string, string?> EmptyArguments =
        new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>());

    public AgentToolName Name { get; init; }

    public IReadOnlyDictionary<string, string?> Arguments { get; init; }
}
