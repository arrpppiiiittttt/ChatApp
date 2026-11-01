using AIChat.Domain.Enums;
using AIChat.Domain.Primitives;

namespace AIChat.Domain.Entities;

/// <summary>
/// Represents a single message within a ChatSession.
/// Each message has a Role (User / Assistant / System), its text content,
/// and a UTC timestamp.
///
/// ChatMessage is part of the ChatSession aggregate.
/// It should only be created via ChatSession.AddMessage() to enforce
/// the aggregate boundary — hence the internal constructor.
/// </summary>
public sealed class ChatMessage : Entity
{
    public Guid        ChatSessionId { get; private set; }
    public MessageRole Role          { get; private set; }
    public string      Content       { get; private set; } = string.Empty;
    public DateTime    TimestampUtc  { get; private set; }

    // Required by EF Core.
    private ChatMessage() { }

    /// <summary>
    /// Internal constructor — only callable from within the Domain assembly.
    /// ChatSession.AddMessage() is the public entry point.
    /// </summary>
    internal ChatMessage(Guid id, Guid chatSessionId, MessageRole role, string content)
    {
        Id            = id;
        ChatSessionId = chatSessionId;
        Role          = role;
        Content       = content;
        TimestampUtc  = DateTime.UtcNow;
    }

}
