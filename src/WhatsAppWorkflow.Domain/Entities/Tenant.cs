using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class Tenant : AggregateRoot<TenantId>
{
    private Tenant()
        : base(default)
    {
    }

    public Tenant(TenantId id, string name, string slug)
        : base(id)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Tenant name is required.", nameof(name)) : name.Trim();
        Slug = string.IsNullOrWhiteSpace(slug) ? throw new ArgumentException("Tenant slug is required.", nameof(slug)) : slug.Trim().ToLowerInvariant();
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}
