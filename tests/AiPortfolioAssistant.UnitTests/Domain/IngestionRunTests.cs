using AiPortfolioAssistant.Domain.Entities;
using AiPortfolioAssistant.Domain.Enums;

namespace AiPortfolioAssistant.UnitTests.Domain;

public sealed class IngestionRunTests
{
    [Fact]
    public void MarkSucceeded_ChangesStatusAndStoresCount()
    {
        var startedAt = DateTimeOffset.UtcNow;
        var run = IngestionRun.Start(startedAt);

        run.MarkSucceeded(12, startedAt.AddMinutes(1));

        Assert.Equal(IngestionStatus.Succeeded, run.Status);
        Assert.Equal(12, run.ProcessedDocuments);
        Assert.NotNull(run.CompletedAt);
        Assert.Null(run.ErrorMessage);
    }

    [Fact]
    public void MarkFailed_StoresErrorMessage()
    {
        var startedAt = DateTimeOffset.UtcNow;
        var run = IngestionRun.Start(startedAt);

        run.MarkFailed(
            "Database unavailable",
            startedAt.AddSeconds(5));

        Assert.Equal(IngestionStatus.Failed, run.Status);
        Assert.Equal("Database unavailable", run.ErrorMessage);
    }

    [Fact]
    public void CompletedRun_CannotBeCompletedAgain()
    {
        var startedAt = DateTimeOffset.UtcNow;
        var run = IngestionRun.Start(startedAt);

        run.MarkSucceeded(5, startedAt.AddSeconds(10));

        Assert.Throws<InvalidOperationException>(() =>
            run.MarkSucceeded(6, startedAt.AddSeconds(20)));
    }

    [Fact]
    public void CompletionBeforeStart_ThrowsException()
    {
        var startedAt = DateTimeOffset.UtcNow;
        var run = IngestionRun.Start(startedAt);

        Assert.Throws<ArgumentException>(() =>
            run.MarkSucceeded(5, startedAt.AddMinutes(-1)));
    }
}