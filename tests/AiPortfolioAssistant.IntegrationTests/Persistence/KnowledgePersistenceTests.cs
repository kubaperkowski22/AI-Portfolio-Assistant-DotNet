using AiPortfolioAssistant.Domain.Entities;
using AiPortfolioAssistant.Infrastructure.Persistence;
using AiPortfolioAssistant.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pgvector;

namespace AiPortfolioAssistant.IntegrationTests.Persistence;

[Collection(PostgreSqlCollection.Name)]
public sealed class KnowledgePersistenceTests(
    PostgreSqlFixture fixture)
{
    [Fact]
    public async Task Documents_WithSameIdAndDifferentLanguages_CanBeSaved()
    {
        // Arrange
        var id = NewDocumentId();

        var polishDocument = CreateDocument(id, "pl");
        var englishDocument = CreateDocument(id, "en");

        await using var scope =
            fixture.Factory.Services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        // Act
        db.KnowledgeDocuments.AddRange(
            polishDocument,
            englishDocument);

        await db.SaveChangesAsync();

        var languages = await db.KnowledgeDocuments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .OrderBy(d => d.Language)
            .Select(d => d.Language)
            .ToListAsync();

        // Assert
        Assert.Equal(
            new[] { "en", "pl" },
            languages);
    }

    [Fact]
    public async Task Chunk_WithEmbedding_CanBeSavedAndLoaded()
    {
        // Arrange
        var document = CreateDocument(NewDocumentId(), "pl");

        var chunk = new KnowledgeChunk(
            document,
            chunkIndex: 0,
            section: "Profile",
            subsection: null,
            content: "Experienced .NET developer.");

        var embeddingValues = new float[1536];
        embeddingValues[0] = 1.0f;

        var embedding = new Vector(embeddingValues);

        await using var scope =
            fixture.Factory.Services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        db.KnowledgeDocuments.Add(document);
        db.KnowledgeChunks.Add(chunk);

        db.Entry(chunk)
            .Property("Embedding")
            .CurrentValue = embedding;

        // Act
        await db.SaveChangesAsync();

        db.ChangeTracker.Clear();

        var savedChunk = await db.KnowledgeChunks
            .SingleAsync(c => c.Id == chunk.Id);

        var savedEmbedding = db.Entry(savedChunk)
            .Property<Vector?>("Embedding")
            .CurrentValue;

        // Assert
        Assert.NotNull(savedEmbedding);
        Assert.Equal(1536, savedEmbedding.ToArray().Length);
        Assert.Equal(1.0f, savedEmbedding.ToArray()[0]);
        Assert.Equal(document.Id, savedChunk.DocumentId);
    }

    [Fact]
    public async Task Chunk_WithMissingDocumentLanguage_ThrowsDbUpdateException()
    {
        // Arrange
        var id = NewDocumentId();

        var polishDocument = CreateDocument(id, "pl");
        var englishDocument = CreateDocument(id, "en");

        var englishChunk = new KnowledgeChunk(
            englishDocument,
            0,
            "Profile",
            null,
            "English content.");

        await using var scope =
            fixture.Factory.Services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        // Save only the Polish document.
        db.KnowledgeDocuments.Add(polishDocument);
        db.KnowledgeChunks.Add(englishChunk);

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => db.SaveChangesAsync());
    }

    [Fact]
    public async Task DeletingDocument_DeletesRelatedChunks()
    {
        // Arrange
        var document = CreateDocument(NewDocumentId(), "pl");

        var chunk = new KnowledgeChunk(
            document,
            0,
            "Profile",
            null,
            "Some knowledge base content.");

        await using var scope =
            fixture.Factory.Services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        db.KnowledgeDocuments.Add(document);
        db.KnowledgeChunks.Add(chunk);

        await db.SaveChangesAsync();

        db.ChangeTracker.Clear();

        // Act
        var savedDocument = await db.KnowledgeDocuments
            .SingleAsync(d =>
                d.Id == document.Id &&
                d.Language == document.Language);

        db.KnowledgeDocuments.Remove(savedDocument);
        await db.SaveChangesAsync();

        // Assert
        var chunkExists = await db.KnowledgeChunks
            .AsNoTracking()
            .AnyAsync(c => c.Id == chunk.Id);

        Assert.False(chunkExists);
    }

    private static string NewDocumentId() =>
        $"test.{Guid.NewGuid():N}";

    private static KnowledgeDocument CreateDocument(
        string id,
        string language)
    {
        return new KnowledgeDocument(
            id: id,
            language: language,
            title: "Test Document",
            sourceType: "profile",
            sourceSlug: null,
            sourcePath: "/o-mnie",
            visibility: "public",
            content: "Test document content.",
            filePath: $"knowledge_base/{language}/{id}.md");
    }
}