using AiPortfolioAssistant.Domain.Entities;

namespace AiPortfolioAssistant.UnitTests.Domain;

public sealed class KnowledgeChunkTests
{
    private static KnowledgeDocument CreateDocument() =>
        new(
            id: "profile.profile",
            language: "pl",
            title: "Profil zawodowy",
            sourceType: "profile",
            sourceSlug: null,
            sourcePath: "/o-mnie",
            visibility: "public",
            content: "Content",
            filePath: "knowledge_base/pl/profile.md");

    [Fact]
    public void Constructor_GeneratesDeterministicId()
    {
        var document = CreateDocument();

        var chunk = new KnowledgeChunk(
            document,
            chunkIndex: 2,
            section: "Experience",
            subsection: null,
            content: "Worked with .NET.");

        Assert.Equal("profile.profile:pl:2", chunk.Id);
        Assert.Equal(document.Id, chunk.DocumentId);
        Assert.Equal(document.Language, chunk.Language);
        Assert.Equal("/o-mnie", chunk.SourcePath);
    }

    [Fact]
    public void Constructor_WithNegativeIndex_ThrowsException()
    {
        var document = CreateDocument();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new KnowledgeChunk(
                document, -1, "Experience", null, "Content"));
    }

    [Fact]
    public void Constructor_WithEmptyContent_ThrowsException()
    {
        var document = CreateDocument();

        Assert.Throws<ArgumentException>(() =>
            new KnowledgeChunk(
                document, 0, "Experience", null, " "));
    }
}