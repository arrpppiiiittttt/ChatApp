using AIChat.Domain.Primitives;

namespace AIChat.Domain.Entities;

/// <summary>
/// Represents an application user.
/// Currently minimal — will be expanded when authentication is added (Phase 8).
/// Kept in Domain because users are a first-class business concept.
/// </summary>
public sealed class User : Entity
{
    public string   Name          { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc  { get; private set; }

    // Required by EF Core.
    private User() { }

    public User(Guid id, string name)
    {
        Id           = id;
        Name         = name;
        CreatedAtUtc = DateTime.UtcNow;
    }

}
