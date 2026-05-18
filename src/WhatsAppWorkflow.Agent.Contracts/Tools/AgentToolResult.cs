using System.Collections.ObjectModel;

namespace WhatsAppWorkflow.Agent.Contracts.Tools;

public sealed record AgentToolResult
{
    public AgentToolResult(AgentToolName name, bool succeeded, string? message = null, IReadOnlyDictionary<string, string?>? data = null)
    {
        Name = name;
        Succeeded = succeeded;
        Message = message;
        Data = data is null
            ? EmptyData
            : new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>(data));
    }

    private static readonly IReadOnlyDictionary<string, string?> EmptyData =
        new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>());

    public AgentToolName Name { get; init; }

    public bool Succeeded { get; init; }

    public string? Message { get; init; }

    public IReadOnlyDictionary<string, string?> Data { get; init; }
}
