using System.Text.Json;
using AiPortfolioAssistant.Api.Models.Portfolio;

namespace AiPortfolioAssistant.Api.Services;

public sealed class PortfolioContentService(
    IWebHostEnvironment environment)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public static string NormalizeLanguage(string? language)
    {
        return language == "en" ? "en" : "pl";
    }

    public async Task<PortfolioContent> LoadAsync(
        string? language,
        CancellationToken cancellationToken = default)
    {
        var normalizedLanguage = NormalizeLanguage(language);

        var filePath = Path.Combine(
            environment.ContentRootPath,
            "Data",
            $"{normalizedLanguage}.json");

        await using var stream = File.OpenRead(filePath);

        var content = await JsonSerializer
            .DeserializeAsync<PortfolioContent>(
                stream,
                JsonOptions,
                cancellationToken);

        return content ?? throw new InvalidDataException(
            $"Portfolio content '{normalizedLanguage}' is empty.");
    }
}