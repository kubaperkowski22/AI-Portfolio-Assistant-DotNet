using AiPortfolioAssistant.Domain.Entities;

namespace AiPortfolioAssistant.Application.Abstractions.KnowledgeBase;

public interface IKnowledgeDocumentChunker
{
    IReadOnlyList<KnowledgeChunk> Chunk(
        KnowledgeDocument document);

    IReadOnlyList<KnowledgeChunk> ChunkMany(
        IEnumerable<KnowledgeDocument> documents);
}