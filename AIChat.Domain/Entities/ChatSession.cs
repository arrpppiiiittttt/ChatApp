using AIChat.Domain.Enums;
using AIChat.Domain.Primitives;

namespace AIChat.Domain.Entities;

/// <summary>
/// Represents a chat conversation session.
/// A ChatSession contains an ordered list of messages between the user and the AI.
/// 
/// Design note: The private constructor with no parameters exists only for EF Core.
/// External code must use the public constructor to ensure a valid session is always
/// created with required data. The AddMessage method enforces that messages are added
/// through the aggregate root — not directly through ChatMessages.
/// </summary>
public sealed class ChatSession : Entity
{
    private readonly List<ChatMessage> _messages = new();

    public Guid   UserId       { get; private set; }
    public string Title        { get; private set; } = string.Empty;
    public DateTime StartedAtUtc  { get; private set; }
    public DateTime UpdatedAtUtc  { get; private set; }

    /// <summary>Navigation property — EF Core populates this via lazy/eager loading.</summary>
    public IReadOnlyCollection<ChatMessage> Messages => _messages.AsReadOnly();

    // Required by EF Core — private so it cannot be called from application code.
    private ChatSession() { }

    public ChatSession(Guid id, Guid userId, string title)
    {
        Id           = id;
        UserId       = userId;
        Title        = title;
        StartedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    // ── Domain Behaviour ──────────────────────────────────────────────────────

    /// <summary>
    /// Adds a message to this session.
    /// Enforces creation through the aggregate root to keep invariants intact.
    /// </summary>
    public void AddMessage(MessageRole role, string content)
    {
        var message = new ChatMessage(Guid.NewGuid(), Id, role, content);
        _messages.Add(message);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>Renames the session title.</summary>
    public void Rename(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentException("Title cannot be empty.", nameof(newTitle));

        Title        = newTitle;
        UpdatedAtUtc = DateTime.UtcNow;
    }

}
