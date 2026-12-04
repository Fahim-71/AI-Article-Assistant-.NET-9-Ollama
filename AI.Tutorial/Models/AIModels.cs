namespace AI.Tutorial.Models;

public sealed record AISettings
{
    public const string SectionName = "AI";
    public string OllamaUrl { get; init; } = "http://localhost:11434";
    public string Model { get; init; } = "llama3";
}

public sealed record ChatMessageDto(string Role, string Content);

public sealed record ChatRequest(
    string Message,
    IReadOnlyList<ChatMessageDto>? History = null);

public sealed record ChatResponse(string Response);
public sealed record HealthResponse(string Status, DateTimeOffset Timestamp);
public sealed record ErrorResponse(string Error);

public sealed class ArticleAnalysis
{
    public string Name { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string[] Tags { get; init; } = [];
}
