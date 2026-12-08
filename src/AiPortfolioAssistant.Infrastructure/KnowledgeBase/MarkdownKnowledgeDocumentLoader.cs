using System.Text;
using AiPortfolioAssistant.Application.Abstractions.KnowledgeBase;
using AiPortfolioAssistant.Domain.Entities;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace AiPortfolioAssistant.Infrastructure.KnowledgeBase;

public sealed class MarkdownKnowledgeDocumentLoader
    : IKnowledgeDocumentLoader
{
    private static readonly UTF8Encoding StrictUtf8 =
        new(encoderShouldEmitUTF8Identifier: false,
            throwOnInvalidBytes: true);

    private readonly IDeserializer _deserializer =
        new DeserializerBuilder()
            .WithDuplicateKeyChecking()
            .Build();

    public async Task<IReadOnlyList<KnowledgeDocument>>
        LoadPublicAsync(
            string knowledgeBaseDirectory,
            CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            knowledgeBaseDirectory);

        var root = Path.GetFullPath(knowledgeBaseDirectory);

        if (!Directory.Exists(root))
        {
            throw new KnowledgeBaseLoadException(
                $"Knowledge-base directory does not exist: {root}");
        }

        var files = new[] { "pl", "en" }
            .SelectMany(language =>
            {
                var directory = Path.Combine(root, language);

                return Directory.Exists(directory)
                    ? Directory.EnumerateFiles(
                        directory,
                        "*.md",
                        SearchOption.AllDirectories)
                    : Enumerable.Empty<string>();
            })
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();

        if (files.Count == 0)
        {
            throw new KnowledgeBaseLoadException(
                $"No Markdown documents found in: {root}");
        }

        var documents = new List<KnowledgeDocument>();
        var identities = new HashSet<(string Id, string Language)>();

        foreach (var file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var document = await ParseFileAsync(
                file,
                root,
                cancellationToken);

            var identity = (document.Id, document.Language);

            if (!identities.Add(identity))
            {
                throw new KnowledgeBaseLoadException(
                    $"Duplicate knowledge document: " +
                    $"id='{document.Id}', " +
                    $"language='{document.Language}'");
            }

            documents.Add(document);
        }

        return documents
            .Where(document => document.Visibility == "public")
            .ToArray();
    }

    private async Task<KnowledgeDocument> ParseFileAsync(
        string filePath,
        string knowledgeBaseRoot,
        CancellationToken cancellationToken)
    {
        var relativeToRoot = Path.GetRelativePath(
            knowledgeBaseRoot,
            filePath);

        var expectedLanguage = relativeToRoot
            .Split(Path.DirectorySeparatorChar)[0];

        var relativeFilePath = Path.GetRelativePath(
                Path.GetDirectoryName(knowledgeBaseRoot)!,
                filePath)
            .Replace('\\', '/');

        string rawText;

        try
        {
            rawText = await File.ReadAllTextAsync(
                filePath,
                StrictUtf8,
                cancellationToken);
        }
        catch (Exception ex) when (
            ex is IOException or
            UnauthorizedAccessException or
            DecoderFallbackException)
        {
            throw new KnowledgeBaseLoadException(
                $"Cannot read knowledge-base file: {relativeFilePath}",
                ex);
        }

        // Accept files with or without a UTF-8 BOM.
        using var reader = new StringReader(
            rawText.TrimStart('\uFEFF'));

        if (reader.ReadLine() != "---")
        {
            throw new KnowledgeBaseLoadException(
                $"Missing YAML front matter in: {relativeFilePath}");
        }

        var yamlBuilder = new StringBuilder();
        var closingDelimiterFound = false;

        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            if (line == "---")
            {
                closingDelimiterFound = true;
                break;
            }

            yamlBuilder.AppendLine(line);
        }

        if (!closingDelimiterFound)
        {
            throw new KnowledgeBaseLoadException(
                $"Invalid YAML front matter structure in: " +
                relativeFilePath);
        }

        var markdownContent = reader.ReadToEnd().Trim();

        MarkdownFrontMatter metadata;

        try
        {
            metadata = _deserializer
                .Deserialize<MarkdownFrontMatter>(
                    yamlBuilder.ToString())
                ?? throw new KnowledgeBaseLoadException(
                    $"YAML front matter is empty in: " +
                    relativeFilePath);
        }
        catch (YamlException ex)
        {
            throw new KnowledgeBaseLoadException(
                $"Invalid YAML in: {relativeFilePath}",
                ex);
        }

        KnowledgeDocument document;

        try
        {
            document = new KnowledgeDocument(
                id: metadata.Id ?? string.Empty,
                language: metadata.Language ?? string.Empty,
                title: metadata.Title ?? string.Empty,
                sourceType: metadata.SourceType ?? string.Empty,
                sourceSlug: metadata.SourceSlug,
                sourcePath: metadata.SourcePath ?? string.Empty,
                visibility: metadata.Visibility ?? string.Empty,
                content: markdownContent,
                filePath: relativeFilePath);
        }
        catch (ArgumentException ex)
        {
            throw new KnowledgeBaseLoadException(
                $"Invalid knowledge document: {relativeFilePath}",
                ex);
        }

        if (document.Language != expectedLanguage)
        {
            throw new KnowledgeBaseLoadException(
                $"Language mismatch in {relativeFilePath}: " +
                $"folder='{expectedLanguage}', " +
                $"metadata='{document.Language}'");
        }

        return document;
    }
}