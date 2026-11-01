namespace AIChat.Infrastructure.AI;

public class AiSettings
{
    public const string SectionName = "AiSettings";

    public string Provider { get; set; } = "HuggingFace";
    public string ModelId { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string? Endpoint { get; set; }
}
