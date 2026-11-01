namespace AIChat.Infrastructure.AI;

/// <summary>
/// Defines the AI chat contract that Infrastructure implements.
/// 
/// Note: In a fuller Clean Architecture, this interface would live in
/// AIChat.Application.Abstractions.AI so handlers can depend on it directly.
/// For now it lives in Infrastructure while we scaffold — we will promote it
/// to Application in Phase 3 when handlers start calling AI services.
/// </summary>
public interface IChatService
{
    /// <summary>
    /// Streams AI-generated response tokens incrementally.
    /// Each yielded string is a token or small chunk — not a full response.
    /// The caller is responsible for accumulating chunks and persisting the
    /// final assembled response.
    /// </summary>
    IAsyncEnumerable<string> GetStreamingChatMessageAsync(
        string userMessage,
        CancellationToken cancellationToken = default);
}
