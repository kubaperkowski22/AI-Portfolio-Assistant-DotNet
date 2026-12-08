using System.ComponentModel.DataAnnotations;

namespace AiPortfolioAssistant.Infrastructure.Options;

public sealed class OpenAiOptions
{
    public const string SectionName = "OpenAI";

    // Optional at application startup.
    // Required when an AI service is actually used.
    public string? ApiKey { get; init; }

    [Required]
    public string ChatModel { get; init; } = string.Empty;

    [Required]
    public string EmbeddingModel { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int EmbeddingDimensions { get; init; }

    [Range(1, int.MaxValue)]
    public int MaxOutputTokens { get; init; }

    [Range(1, 300)]
    public int TimeoutSeconds { get; init; }
}