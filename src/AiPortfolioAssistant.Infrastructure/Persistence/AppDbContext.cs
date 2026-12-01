using AiPortfolioAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiPortfolioAssistant.Infrastructure.Persistence;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<KnowledgeDocument> KnowledgeDocuments =>
        Set<KnowledgeDocument>();

    public DbSet<KnowledgeChunk> KnowledgeChunks =>
        Set<KnowledgeChunk>();

    public DbSet<IngestionRun> IngestionRuns =>
        Set<IngestionRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}