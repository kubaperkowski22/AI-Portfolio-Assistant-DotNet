using AiPortfolioAssistant.Domain.Enums;

namespace AiPortfolioAssistant.Domain.Entities;

public sealed class IngestionRun
{
    private IngestionRun() { } // EF Core

    public Guid Id { get; private set; }
    public IngestionStatus Status { get; private set; }
    public DateTimeOffset StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public int ProcessedDocuments { get; private set; }
    public string? ErrorMessage { get; private set; }

    public static IngestionRun Start(DateTimeOffset startedAt)
    {
        return new IngestionRun
        {
            Id = Guid.NewGuid(),
            Status = IngestionStatus.Running,
            StartedAt = startedAt
        };
    }

    public void MarkSucceeded(
        int processedDocuments,
        DateTimeOffset completedAt)
    {
        EnsureRunning();
        EnsureValidCompletionTime(completedAt);

        if (processedDocuments < 0)
            throw new ArgumentOutOfRangeException(
                nameof(processedDocuments));

        ProcessedDocuments = processedDocuments;
        CompletedAt = completedAt;
        Status = IngestionStatus.Succeeded;
    }

    public void MarkFailed(
        string errorMessage,
        DateTimeOffset completedAt)
    {
        EnsureRunning();
        EnsureValidCompletionTime(completedAt);
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);

        ErrorMessage = errorMessage.Trim();
        CompletedAt = completedAt;
        Status = IngestionStatus.Failed;
    }

    private void EnsureRunning()
    {
        if (Status != IngestionStatus.Running)
            throw new InvalidOperationException(
                "Ingestion run has already finished.");
    }

    private void EnsureValidCompletionTime(
        DateTimeOffset completedAt)
    {
        if (completedAt < StartedAt)
            throw new ArgumentException(
                "Completion cannot precede start time.",
                nameof(completedAt));
    }
}