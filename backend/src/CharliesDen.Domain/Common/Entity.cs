namespace CharliesDen.Domain.Common;

/// <summary>
/// Base class for everything with an identity.
/// Ids are version-7 GUIDs: globally unique like any GUID, but time-ordered,
/// so they don't fragment a clustered index the way random v4 GUIDs do.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.CreateVersion7();
}

/// <summary>
/// Entities that track when they were created and last changed.
/// The timestamps are set by <c>AuditingInterceptor</c> in the Infrastructure layer,
/// so domain code never has to remember to set them.
/// </summary>
public abstract class AuditableEntity : Entity
{
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
