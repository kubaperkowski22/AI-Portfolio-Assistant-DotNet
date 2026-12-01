using AiPortfolioAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiPortfolioAssistant.Infrastructure.Persistence.Configurations;

public sealed class IngestionRunConfiguration
    : IEntityTypeConfiguration<IngestionRun>
{
    public void Configure(
        EntityTypeBuilder<IngestionRun> builder)
    {
        builder.ToTable("IngestionRuns", table =>
        {
            table.HasCheckConstraint(
                "CK_IngestionRuns_ProcessedDocuments",
                "\"ProcessedDocuments\" >= 0");
        });

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedNever();

        builder.Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(r => r.StartedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(r => r.CompletedAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(r => r.ProcessedDocuments)
            .IsRequired();

        builder.Property(r => r.ErrorMessage)
            .HasColumnType("text");

        builder.HasIndex(r => r.StartedAt);
    }
}