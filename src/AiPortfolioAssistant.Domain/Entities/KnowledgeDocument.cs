using System.Text.RegularExpressions;

namespace AiPortfolioAssistant.Domain.Entities;

public sealed class KnowledgeDocument
{
    private static readonly Regex IdPattern =
        new(@"^[a-z0-9][a-z0-9._-]*$", RegexOptions.Compiled);

    private static readonly Regex SlugPattern =
        new(@"^[a-z0-9][a-z0-9-]*$", RegexOptions.Compiled);

    private static readonly HashSet<string> AllowedSourceTypes =
    [
        "profile",
        "experience",
        "education",
        "skills",
        "project"
    ];

    private KnowledgeDocument() { } // EF Core

    public string Id { get; private set; } = string.Empty;
    public string Language { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string SourceType { get; private set; } = string.Empty;
    public string? SourceSlug { get; private set; }
    public string SourcePath { get; private set; } = string.Empty;
    public string Visibility { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public string FilePath { get; private set; } = string.Empty;

    public KnowledgeDocument(
        string id,
        string language,
        string title,
        string sourceType,
        string? sourceSlug,
        string sourcePath,
        string visibility,
        string content,
        string filePath)
    {
        Id = RequireText(id, nameof(id));
        Language = RequireText(language, nameof(language));
        Title = RequireText(title, nameof(title));
        SourceType = RequireText(sourceType, nameof(sourceType));
        SourceSlug = sourceSlug?.Trim();
        SourcePath = RequireText(sourcePath, nameof(sourcePath));
        Visibility = RequireText(visibility, nameof(visibility));
        Content = RequireText(content, nameof(content));
        FilePath = RequireText(filePath, nameof(filePath));

        Validate();
    }

    private void Validate()
    {
        if (!IdPattern.IsMatch(Id))
            throw new ArgumentException("Invalid document ID.");

        if (Language is not ("pl" or "en"))
            throw new ArgumentException("Unsupported language.");

        if (!AllowedSourceTypes.Contains(SourceType))
            throw new ArgumentException("Unsupported source type.");

        if (Visibility is not ("public" or "draft"))
            throw new ArgumentException("Invalid visibility.");

        if (!SourcePath.StartsWith('/'))
            throw new ArgumentException("Source path must start with '/'.");

        if (SourceType == "project")
        {
            if (SourceSlug is null ||
                !SlugPattern.IsMatch(SourceSlug))
            {
                throw new ArgumentException(
                    "A project must have a valid source slug.");
            }
        }
        else if (SourceSlug is not null)
        {
            throw new ArgumentException(
                "Source slug is only allowed for projects.");
        }
    }

    private static string RequireText(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                $"{name} cannot be empty.", name);

        return value.Trim();
    }
}