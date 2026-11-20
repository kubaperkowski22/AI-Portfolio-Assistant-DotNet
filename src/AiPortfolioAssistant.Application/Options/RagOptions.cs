using System.ComponentModel.DataAnnotations;

namespace AiPortfolioAssistant.Application.Options;

public sealed class RagOptions
{
    public const string SectionName = "Rag";

    [Range(1, 50)]
    public int TopK { get; init; }

    [Range(0, 2)]
    public int PreviousUserMessages { get; init; }
}