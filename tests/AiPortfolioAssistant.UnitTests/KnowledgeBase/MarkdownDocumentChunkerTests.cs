using AiPortfolioAssistant.Application.KnowledgeBase;
using AiPortfolioAssistant.Domain.Entities;

namespace AiPortfolioAssistant.UnitTests.KnowledgeBase;

public sealed class MarkdownDocumentChunkerTests
{
    private readonly MarkdownDocumentChunker _chunker = new();

    [Fact]
    public void Chunk_WithHeadings_PreservesSectionAndSubsection()
    {
        // Arrange
        var document = CreateDocument(
            """
            # Test Project
            ## First section

            First paragraph.

            ### Details

            Detailed information.
            ## Second section

            Last paragraph in the document.
            """);

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        Assert.Equal(3, chunks.Count);

        Assert.Collection(chunks,
            first =>
            {
                Assert.Equal("First section", first.Section);
                Assert.Null(first.Subsection);
                Assert.Equal("First paragraph.", first.Content);
            },
            second =>
            {
                Assert.Equal("First section", second.Section);
                Assert.Equal("Details", second.Subsection);
                Assert.Equal("Detailed information.", second.Content);
            },
            third =>
            {
                Assert.Equal("Second section", third.Section);
                Assert.Null(third.Subsection);
                Assert.Equal(
                    "Last paragraph in the document.",
                    third.Content);
            });
    }

    [Fact]
    public void Chunk_ContentBeforeFirstH2_UsesDocumentTitle()
    {
        // Arrange
        var document = CreateDocument(
            "Introduction.\n## Experience\nWorked with .NET.");

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        Assert.Equal(2, chunks.Count);
        Assert.Equal(document.Title, chunks[0].Section);
        Assert.Equal("Introduction.", chunks[0].Content);
        Assert.Equal("Experience", chunks[1].Section);
    }

    [Fact]
    public void Chunk_H1_FlushesWithoutChangingCurrentSection()
    {
        // Arrange
        var document = CreateDocument(
            "## Skills\nC#\n# Another title\n.NET");

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        Assert.Equal(2, chunks.Count);
        Assert.All(
            chunks,
            chunk => Assert.Equal("Skills", chunk.Section));
    }

    [Fact]
    public void Chunk_NewH2_ResetsSubsection()
    {
        // Arrange
        var document = CreateDocument(
            "## Stack\n### Database\nPostgreSQL\n## Testing\nxUnit");

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        Assert.Equal(2, chunks.Count);

        Assert.Equal("Database", chunks[0].Subsection);
        Assert.Equal("Testing", chunks[1].Section);
        Assert.Null(chunks[1].Subsection);
    }

    [Fact]
    public void Chunk_DocumentWithOnlyHeadings_ReturnsNoChunks()
    {
        // Arrange
        var document = CreateDocument(
            "# Title\n## Section\n### Subsection");

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        Assert.Empty(chunks);
    }

    [Fact]
    public void Chunk_H4_IsPreservedAsContent()
    {
        // Arrange
        var document = CreateDocument(
            "#### Note\nSome text.");

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        var chunk = Assert.Single(chunks);

        Assert.Equal(
            "#### Note\nSome text.",
            chunk.Content);
    }

    [Fact]
    public void Chunk_HeadingWithoutSpace_IsPreservedAsContent()
    {
        // Arrange
        var document = CreateDocument(
            "##NotAHeading\nSome text.");

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        var chunk = Assert.Single(chunks);

        Assert.Equal(
            "##NotAHeading\nSome text.",
            chunk.Content);
    }

    [Fact]
    public void Chunk_WithCrLf_NormalizesLineEndings()
    {
        // Arrange
        var document = CreateDocument(
            "## Section\r\n\r\nFirst\r\n\r\nSecond\r\n");

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        var chunk = Assert.Single(chunks);

        Assert.Equal("Section", chunk.Section);
        Assert.Equal("First\n\nSecond", chunk.Content);
    }

    [Fact]
    public void Chunk_GeneratesDeterministicIds()
    {
        // Arrange
        var document = CreateDocument(
            "## Skills\nC#\n### Backend\nASP.NET Core",
            language: "en");

        // Act
        var firstRun = _chunker.Chunk(document);
        var secondRun = _chunker.Chunk(document);

        // Assert
        Assert.Equal(
            new[]
            {
                "profile.profile:en:0",
                "profile.profile:en:1"
            },
            firstRun.Select(c => c.Id).ToArray());

        Assert.Equal(
            firstRun.Select(c => c.Id),
            secondRun.Select(c => c.Id));

        Assert.Equal(
            firstRun.Select(c => c.Content),
            secondRun.Select(c => c.Content));
    }

    [Fact]
    public void Chunk_LongSection_RemainsSingleChunk()
    {
        // Arrange
        var content = new string('A', 4000);
        var document = CreateDocument(content);

        // Act
        var chunks = _chunker.Chunk(document);

        // Assert
        var chunk = Assert.Single(chunks);

        Assert.Equal(content, chunk.Content);
    }

    [Fact]
    public void ChunkMany_PreservesDocumentOrder()
    {
        // Arrange
        var polishDocument = CreateDocument(
            "## Profile\nPolish content.",
            language: "pl");

        var englishDocument = CreateDocument(
            "## Profile\nEnglish content.",
            language: "en");

        // Act
        var chunks = _chunker.ChunkMany(
            [polishDocument, englishDocument]);

        // Assert
        Assert.Equal(2, chunks.Count);

        Assert.Equal(
            "profile.profile:pl:0",
            chunks[0].Id);

        Assert.Equal(
            "profile.profile:en:0",
            chunks[1].Id);
    }

    [Fact]
    public void ChunkMany_WithEmptyCollection_ReturnsEmpty()
    {
        // Act
        var chunks = _chunker.ChunkMany(
            Array.Empty<KnowledgeDocument>());

        // Assert
        Assert.Empty(chunks);
    }

    private static KnowledgeDocument CreateDocument(
        string content,
        string language = "pl")
    {
        return new KnowledgeDocument(
            id: "profile.profile",
            language: language,
            title: "Test document",
            sourceType: "profile",
            sourceSlug: null,
            sourcePath: "/o-mnie",
            visibility: "public",
            content: content,
            filePath: $"knowledge_base/{language}/profile.md");
    }
}