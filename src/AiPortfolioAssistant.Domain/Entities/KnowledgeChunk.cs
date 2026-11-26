namespace AiPortfolioAssistant.Domain.Entities;

public sealed class KnowledgeChunk
{
    private KnowledgeChunk() { } // EF Core

    public string Id { get; private set; } = string.Empty;
    public string DocumentId { get; private set; } = string.Empty;
    public string Language { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string SourceType { get; private set; } = string.Empty;
    public string? SourceSlug { get; private set; }
    public string SourcePath { get; private set; } = string.Empty;
    public string Section { get; private set; } = string.Empty;
    public string? Subsection { get; private set; }
    public int ChunkIndex { get; private set; }
    public string Content { get; private set; } = string.Empty;

    public KnowledgeChunk(
        KnowledgeDocument document,
        int chunkIndex,
        string section,
        string? subsection,
        string content)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (chunkIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(chunkIndex));

        ArgumentException.ThrowIfNullOrWhiteSpace(section);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        Id = $"{document.Id}:{document.Language}:{chunkIndex}";
        DocumentId = document.Id;
        Language = document.Language;
        Title = document.Title;
        SourceType = document.SourceType;
        SourceSlug = document.SourceSlug;
        SourcePath = document.SourcePath;

        Section = section.Trim();
        Subsection = string.IsNullOrWhiteSpace(subsection)
            ? null
            : subsection.Trim();

        ChunkIndex = chunkIndex;
        Content = content.Trim();
    }
}