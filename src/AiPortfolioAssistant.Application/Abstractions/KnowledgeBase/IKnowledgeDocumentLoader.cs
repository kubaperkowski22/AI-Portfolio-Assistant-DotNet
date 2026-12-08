using AiPortfolioAssistant.Domain.Entities;

namespace AiPortfolioAssistant.Application.Abstractions.KnowledgeBase;

public interface IKnowledgeDocumentLoader
{
    Task<IReadOnlyList<KnowledgeDocument>> LoadPublicAsync(
        string knowledgeBaseDirectory,
        CancellationToken cancellationToken = default);
}