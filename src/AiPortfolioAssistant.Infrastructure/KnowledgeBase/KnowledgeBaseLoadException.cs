namespace AiPortfolioAssistant.Infrastructure.KnowledgeBase;

public sealed class KnowledgeBaseLoadException : Exception
{
    public KnowledgeBaseLoadException(string message)
        : base(message)
    {
    }

    public KnowledgeBaseLoadException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}