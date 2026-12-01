using AiPortfolioAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pgvector;

namespace AiPortfolioAssistant.Infrastructure.Persistence.Configurations;

public sealed class KnowledgeChunkConfiguration
    : IEntityTypeConfiguration<KnowledgeChunk>
{
    public void Configure(
        EntityTypeBuilder<KnowledgeChunk> builder)
    {
        builder.ToTable("KnowledgeChunks", table =>
        {
            table.HasCheckConstraint(
                "CK_KnowledgeChunks_ChunkIndex",
                "\"ChunkIndex\" >= 0");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasMaxLength(300)
            .ValueGeneratedNever();

        builder.Property(c => c.DocumentId)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(c => c.Language)
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(c => c.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(c => c.SourceType)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(c => c.SourceSlug)
            .HasMaxLength(256);

        builder.Property(c => c.SourcePath)
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(c => c.Section)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(c => c.Subsection)
            .HasMaxLength(500);

        builder.Property(c => c.ChunkIndex)
            .IsRequired();

        builder.Property(c => c.Content)
            .HasColumnType("text")
            .IsRequired();

        // Shadow property - not exposed in Domain.
        builder.Property<Vector?>("Embedding")
            .HasColumnType("vector(1536)")
            .IsRequired(false);

        builder.HasOne<KnowledgeDocument>()
            .WithMany()
            .HasForeignKey(c => new
            {
                c.DocumentId,
                c.Language
            })
            .HasPrincipalKey(d => new
            {
                d.Id,
                d.Language
            })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new
        {
            c.DocumentId,
            c.Language,
            c.ChunkIndex
        }).IsUnique();

        builder.HasIndex(c => new
        {
            c.Language,
            c.SourceType
        });
    }
}