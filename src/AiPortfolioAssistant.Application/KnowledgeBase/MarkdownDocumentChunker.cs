using System.Text.RegularExpressions;
using AiPortfolioAssistant.Application.Abstractions.KnowledgeBase;
using AiPortfolioAssistant.Domain.Entities;

namespace AiPortfolioAssistant.Application.KnowledgeBase;

public sealed class MarkdownDocumentChunker
    : IKnowledgeDocumentChunker
{
    private static readonly Regex HeadingPattern = new(
        @"^(#{1,3})\s+(.+?)\s*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public IReadOnlyList<KnowledgeChunk> Chunk(
        KnowledgeDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var chunks = new List<KnowledgeChunk>();

        var currentSection = document.Title;
        string? currentSubsection = null;

        var currentLines = new List<string>();

        void FlushChunk()
        {
            var content = string.Join("\n", currentLines).Trim();

            currentLines.Clear();

            if (string.IsNullOrWhiteSpace(content))
            {
                return;
            }

            var chunk = new KnowledgeChunk(
                document: document,
                chunkIndex: chunks.Count,
                section: currentSection,
                subsection: currentSubsection,
                content: content);

            chunks.Add(chunk);
        }

        using var reader = new StringReader(document.Content);

        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            var match = HeadingPattern.Match(line);

            if (!match.Success)
            {
                currentLines.Add(line);
                continue;
            }

            // Save content belonging to the previous section.
            FlushChunk();

            var headingLevel = match.Groups[1].Value.Length;
            var headingText = match.Groups[2].Value.Trim();

            switch (headingLevel)
            {
                case 1:
                    // H1 is a document title, not a section.
                    break;

                case 2:
                    currentSection = headingText;
                    currentSubsection = null;
                    break;

                case 3:
                    currentSubsection = headingText;
                    break;
            }
        }

        // Save the last section of the document.
        FlushChunk();

        return chunks.ToArray();
    }

    public IReadOnlyList<KnowledgeChunk> ChunkMany(
        IEnumerable<KnowledgeDocument> documents)
    {
        ArgumentNullException.ThrowIfNull(documents);

        return documents
            .SelectMany(Chunk)
            .ToArray();
    }
}