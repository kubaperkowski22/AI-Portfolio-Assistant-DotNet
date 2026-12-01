using AiPortfolioAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiPortfolioAssistant.Infrastructure.Persistence.Configurations;

public sealed class KnowledgeDocumentConfiguration
    : IEntityTypeConfiguration<KnowledgeDocument>
{
    public void Configure(
        EntityTypeBuilder<KnowledgeDocument> builder)
    {
        builder.ToTable("KnowledgeDocuments", table =>
        {
            table.HasCheckConstraint(
                "CK_KnowledgeDocuments_Language",
                "\"Language\" IN ('pl', 'en')");

            table.HasCheckConstraint(
                "CK_KnowledgeDocuments_Visibility",
                "\"Visibility\" IN ('public', 'draft')");
        });

        builder.HasKey(d => new { d.Id, d.Language });

        builder.Property(d => d.Id)
            .HasMaxLength(256)
            .ValueGeneratedNever();

        builder.Property(d => d.Language)
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(d => d.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(d => d.SourceType)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(d => d.SourceSlug)
            .HasMaxLength(256);

        builder.Property(d => d.SourcePath)
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(d => d.Visibility)
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(d => d.Content)
            .HasColumnType("text")
            .IsRequired();

        builder.Property(d => d.FilePath)
            .HasMaxLength(1024)
            .IsRequired();

        builder.HasIndex(d => d.FilePath)
            .IsUnique();

        builder.HasIndex(d => new
        {
            d.Language,
            d.Visibility
        });
    }
}