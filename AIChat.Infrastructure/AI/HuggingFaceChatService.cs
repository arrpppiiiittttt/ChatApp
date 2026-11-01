using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace AIChat.Infrastructure.AI;

public class HuggingFaceChatService : IChatService
{
    private readonly HttpClient _httpClient;
    private readonly AiSettings _settings;

    public HuggingFaceChatService(HttpClient httpClient, IOptions<AiSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
    }

    public async IAsyncEnumerable<string> GetStreamingChatMessageAsync(string userMessage, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var request = new
        {
            model = _settings.ModelId,
            messages = new[] { new { role = "user", content = userMessage } },
            stream = true,
            max_tokens = 500
        };

        // Using the Global OpenAI-compatible endpoint
        var url = "https://api-inference.huggingface.co/v1/chat/completions";
        
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
        httpRequest.Content = JsonContent.Create(request);

        using var response = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new Exception($"HuggingFace API error ({response.StatusCode}): {error}");
        }

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data: ")) continue;
            
            var data = line.Substring(6).Trim();
            if (data == "[DONE]") break;

            string? content = null;
            try
            {
                using var doc = JsonDocument.Parse(data);
                if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var delta = choices[0].GetProperty("delta");
                    if (delta.TryGetProperty("content", out var contentElement))
                    {
                        content = contentElement.GetString();
                    }
                }
            }
            catch
            {
                // Ignore malformed JSON in stream
            }

            if (!string.IsNullOrEmpty(content)) yield return content;
        }
    }
}
