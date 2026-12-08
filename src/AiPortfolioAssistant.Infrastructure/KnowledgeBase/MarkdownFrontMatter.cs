using YamlDotNet.Serialization;

namespace AiPortfolioAssistant.Infrastructure.KnowledgeBase;

public sealed class MarkdownFrontMatter
{
    [YamlMember(Alias = "id")]
    public string? Id { get; set; }

    [YamlMember(Alias = "language")]
    public string? Language { get; set; }

    [YamlMember(Alias = "title")]
    public string? Title { get; set; }

    [YamlMember(Alias = "source_type")]
    public string? SourceType { get; set; }

    [YamlMember(Alias = "source_slug")]
    public string? SourceSlug { get; set; }

    [YamlMember(Alias = "source_path")]
    public string? SourcePath { get; set; }

    [YamlMember(Alias = "visibility")]
    public string? Visibility { get; set; }
}