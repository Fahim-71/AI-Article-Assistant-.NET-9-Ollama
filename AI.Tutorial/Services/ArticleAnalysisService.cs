using AI.Tutorial.Models;
using Microsoft.Extensions.AI;
using System.Text.RegularExpressions;

namespace AI.Tutorial.Services;

public sealed class ArticleAnalysisService(IChatClient chatClient, IWebHostEnvironment environment)
{
    private readonly IChatClient _chatClient = chatClient;
    private readonly string _postsDirectory = Path.Combine(environment.ContentRootPath, "posts");

    public IReadOnlyList<string> GetArticleNames() =>
        Directory.Exists(_postsDirectory)
            ? Directory.GetFiles(_postsDirectory, "*.mdx")
                .Select(Path.GetFileNameWithoutExtension)
                .Where(name => name is not null)
                .Select(name => name!)
                .Order()
                .ToArray()
            : [];

    public async Task<ArticleAnalysis?> AnalyzeAsync(string name, CancellationToken cancellationToken)
    {
        if (!TryGetArticlePath(name, out var path))
            return null;

        var content = await File.ReadAllTextAsync(path, cancellationToken);
        var title = ReadTitle(content);

        var prompt = $$"""
            Analyze the following article and return one compact RFC8259 JSON object.
            Do not add markdown or commentary.
            Use this exact shape:
            {"title":"article title","summary":"summary in no more than 100 words","tags":["lowercase","tags"]}

            Article:
            {{content}}
            """;

        var result = await _chatClient.CompleteAsync<ArticleAnalysisResult>(prompt, cancellationToken: cancellationToken);
        return new ArticleAnalysis
        {
            Name = name,
            Title = string.IsNullOrWhiteSpace(result.Result.Title) ? title : result.Result.Title,
            Summary = result.Result.Summary,
            Tags = result.Result.Tags.Where(tag => !string.IsNullOrWhiteSpace(tag))
                .Select(tag => tag.Trim().ToLowerInvariant())
                .Distinct()
                .ToArray()
        };
    }

    private bool TryGetArticlePath(string name, out string path)
    {
        path = string.Empty;
        if (!Regex.IsMatch(name, @"^[A-Za-z0-9_-]+$"))
            return false;

        var candidate = Path.Combine(_postsDirectory, $"{name}.mdx");
        if (!File.Exists(candidate))
            return false;

        path = candidate;
        return true;
    }

    private static string ReadTitle(string content)
    {
        var match = Regex.Match(content, @"(?im)^title\s*[:=]\s*[""']?(?<title>.+?)[""']?\s*$");
        return match.Success ? match.Groups["title"].Value.Trim() : "Untitled";
    }

    public sealed class ArticleAnalysisResult
    {
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string[] Tags { get; set; } = [];
    }
}
