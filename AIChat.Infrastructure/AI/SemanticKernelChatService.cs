using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Runtime.CompilerServices;

namespace AIChat.Infrastructure.AI;

/// <summary>
/// AI chat service implementation using Microsoft Semantic Kernel.
///
/// Why Semantic Kernel here?
///   SK provides a unified abstraction over different LLM providers. 
///   Today we use HuggingFace. Tomorrow we could swap to Azure OpenAI or Ollama
///   by changing the Kernel configuration in DependencyInjection.cs — this
///   class and everything above it stays identical.
///
/// Why not SK in Application?
///   The Application layer must not know about AI provider details.
///   It depends on IChatService. Infrastructure decides how to fulfil that contract.
///
/// Streaming design:
///   We use IAsyncEnumerable to stream tokens. The caller (eventually a controller)
///   receives each token as it arrives from the model and immediately forwards it
///   to the HTTP response via SSE — no buffering of the full response.
/// </summary>
public sealed class SemanticKernelChatService : IChatService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chatCompletionService;

    public SemanticKernelChatService(Kernel kernel)
    {
        _kernel = kernel;
        // IChatCompletionService is registered inside the Kernel's service collection
        // by AddHuggingFaceChatCompletion(). We retrieve it from there.
        _chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();
    }

    public async IAsyncEnumerable<string> GetStreamingChatMessageAsync(
        string userMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var history = new ChatHistory();
        history.AddUserMessage(userMessage);

        var responseStream = _chatCompletionService.GetStreamingChatMessageContentsAsync(
            history,
            kernel: _kernel,
            cancellationToken: cancellationToken);

        await foreach (var content in responseStream.WithCancellation(cancellationToken))
        {
            if (!string.IsNullOrEmpty(content.Content))
            {
                yield return content.Content;
            }
        }
    }
}
