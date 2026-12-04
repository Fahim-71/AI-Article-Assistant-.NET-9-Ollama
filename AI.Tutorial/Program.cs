using AI.Tutorial.Models;
using AI.Tutorial.Services;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<AISettings>()
    .Bind(builder.Configuration.GetSection(AISettings.SectionName))
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.OllamaUrl), "OllamaUrl is required.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Model), "Model is required.")
    .ValidateOnStart();

builder.Services.AddSingleton<IChatClient>(services =>
{
    var settings = services.GetRequiredService<Microsoft.Extensions.Options.IOptions<AISettings>>().Value;
    return new OllamaChatClient(new Uri(settings.OllamaUrl), settings.Model);
});

builder.Services.AddScoped<ArticleAnalysisService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new HealthResponse("healthy", DateTimeOffset.UtcNow)));

app.MapPost("/api/chat", async (ChatRequest request, IChatClient chatClient, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
        return Results.BadRequest(new ErrorResponse("Message is required."));

    var history = (request.History ?? Array.Empty<ChatMessageDto>())
        .Select(message => new ChatMessage(
            message.Role.Equals("assistant", StringComparison.OrdinalIgnoreCase) ? ChatRole.Assistant : ChatRole.User,
            message.Content))
        .ToList();

    history.Add(new ChatMessage(ChatRole.User, request.Message));
    var completion = await chatClient.CompleteAsync(history, cancellationToken: cancellationToken);
    return Results.Ok(new ChatResponse(completion.Message.Text ?? string.Empty));
})
.WithName("Chat")
.WithSummary("Send a message to the local Ollama model.");

app.MapPost("/api/chat/stream", async (HttpContext context, ChatRequest request, IChatClient chatClient, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new ErrorResponse("Message is required."), cancellationToken);
        return;
    }

    var history = (request.History ?? Array.Empty<ChatMessageDto>())
        .Select(message => new ChatMessage(
            message.Role.Equals("assistant", StringComparison.OrdinalIgnoreCase) ? ChatRole.Assistant : ChatRole.User,
            message.Content))
        .ToList();
    history.Add(new ChatMessage(ChatRole.User, request.Message));

    context.Response.Headers.Append("Content-Type", "text/event-stream");
    context.Response.Headers.Append("Cache-Control", "no-cache");
    await foreach (var item in chatClient.CompleteStreamingAsync(history, cancellationToken: cancellationToken))
    {
        if (!string.IsNullOrEmpty(item.Text))
            await context.Response.WriteAsync($"data: {item.Text.Replace("\r", "\\r").Replace("\n", "\\n")}\n\n", cancellationToken);
    }
    await context.Response.WriteAsync("data: [DONE]\n\n", cancellationToken);
});

app.MapGet("/api/articles", (ArticleAnalysisService service) =>
    Results.Ok(service.GetArticleNames()));

app.MapGet("/api/articles/{name}", async (string name, ArticleAnalysisService service, CancellationToken cancellationToken) =>
{
    var article = await service.AnalyzeAsync(name, cancellationToken);
    return article is null ? Results.NotFound(new ErrorResponse("Article not found.")) : Results.Ok(article);
});

app.Run();
