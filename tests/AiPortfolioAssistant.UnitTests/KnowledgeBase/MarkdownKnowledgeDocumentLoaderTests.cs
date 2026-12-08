using System.Text;
using AiPortfolioAssistant.Infrastructure.KnowledgeBase;

namespace AiPortfolioAssistant.UnitTests.KnowledgeBase;

public sealed class MarkdownKnowledgeDocumentLoaderTests : IDisposable
{
    private readonly string _temporaryDirectory = Path.Combine(
        Path.GetTempPath(),
        "AiPortfolioAssistantTests",
        Guid.NewGuid().ToString("N"));

    private readonly string _knowledgeBasePath;

    private readonly MarkdownKnowledgeDocumentLoader _loader = new();

    public MarkdownKnowledgeDocumentLoaderTests()
    {
        _knowledgeBasePath = Path.Combine(
            _temporaryDirectory,
            "knowledge_base");

        Directory.CreateDirectory(_knowledgeBasePath);
    }

    [Fact]
    public async Task LoadPublicAsync_WithValidDocuments_ReturnsBothLanguages()
    {
        // Arrange
        await WriteDocumentAsync("pl");
        await WriteDocumentAsync("en");

        // Act
        var documents = await _loader.LoadPublicAsync(
            _knowledgeBasePath);

        // Assert
        Assert.Equal(2, documents.Count);

        Assert.Equal(
            new[] { "en", "pl" },
            documents.Select(d => d.Language).ToArray());

        Assert.Equal(
            "knowledge_base/pl/profile.md",
            documents.Single(d => d.Language == "pl").FilePath);
    }

    [Fact]
    public async Task LoadPublicAsync_ExcludesDraftDocuments()
    {
        // Arrange
        await WriteDocumentAsync("pl");

        await WriteDocumentAsync(
            "pl",
            fileName: "draft.md",
            id: "profile.draft",
            visibility: "draft");

        // Act
        var documents = await _loader.LoadPublicAsync(
            _knowledgeBasePath);

        // Assert
        Assert.Single(documents);
        Assert.Equal("profile.profile", documents[0].Id);
    }

    [Fact]
    public async Task LoadPublicAsync_InvalidDraft_ThrowsException()
    {
        // Arrange
        await WriteDocumentAsync(
            "pl",
            visibility: "draft",
            includeTitle: false);

        // Act & Assert
        await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
            () => _loader.LoadPublicAsync(_knowledgeBasePath));
    }

    [Fact]
    public async Task LoadPublicAsync_LanguageMismatch_ThrowsException()
    {
        // Arrange
        await WriteDocumentAsync(
            folderLanguage: "pl",
            metadataLanguage: "en");

        // Act & Assert
        var exception =
            await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
                () => _loader.LoadPublicAsync(_knowledgeBasePath));

        Assert.Contains("Language mismatch", exception.Message);
    }

    [Fact]
    public async Task LoadPublicAsync_DuplicateIdentity_ThrowsException()
    {
        // Arrange
        await WriteDocumentAsync(
            "pl",
            fileName: "first.md");

        await WriteDocumentAsync(
            "pl",
            fileName: "second.md");

        // Act & Assert
        var exception =
            await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
                () => _loader.LoadPublicAsync(_knowledgeBasePath));

        Assert.Contains("Duplicate", exception.Message);
    }

    [Fact]
    public async Task LoadPublicAsync_MissingFrontMatter_ThrowsException()
    {
        // Arrange
        await WriteRawAsync(
            "pl",
            "invalid.md",
            "# Document without YAML front matter");

        // Act & Assert
        await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
            () => _loader.LoadPublicAsync(_knowledgeBasePath));
    }

    [Fact]
    public async Task LoadPublicAsync_UnclosedFrontMatter_ThrowsException()
    {
        // Arrange
        await WriteRawAsync(
            "pl",
            "invalid.md",
            "---\nid: profile.profile\nlanguage: pl");

        // Act & Assert
        await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
            () => _loader.LoadPublicAsync(_knowledgeBasePath));
    }

    [Fact]
    public async Task LoadPublicAsync_InvalidYaml_ThrowsException()
    {
        // Arrange
        await WriteRawAsync(
            "pl",
            "invalid.md",
            "---\nid: [unterminated\n---\n# Content");

        // Act & Assert
        await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
            () => _loader.LoadPublicAsync(_knowledgeBasePath));
    }

    [Fact]
    public async Task LoadPublicAsync_UnknownMetadataField_ThrowsException()
    {
        // Arrange
        var path = await WriteDocumentAsync("pl");
        var content = await File.ReadAllTextAsync(path);

        content = content.Replace(
            "visibility: public",
            "visibility: public\nunknown_field: value");

        await File.WriteAllTextAsync(path, content);

        // Act & Assert
        await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
            () => _loader.LoadPublicAsync(_knowledgeBasePath));
    }

    [Fact]
    public async Task LoadPublicAsync_EmptyDirectory_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KnowledgeBaseLoadException>(
            () => _loader.LoadPublicAsync(_knowledgeBasePath));
    }

    [Fact]
    public async Task LoadPublicAsync_SupportsUtf8Bom()
    {
        // Arrange
        var path = await WriteDocumentAsync("pl");
        var content = await File.ReadAllTextAsync(path);

        await File.WriteAllTextAsync(
            path,
            content,
            new UTF8Encoding(true));

        // Act
        var documents = await _loader.LoadPublicAsync(
            _knowledgeBasePath);

        // Assert
        Assert.Single(documents);
        Assert.Equal("profile.profile", documents[0].Id);
    }

    [Fact]
    public async Task LoadPublicAsync_ProjectWithSlug_IsValid()
    {
        // Arrange
        await WriteDocumentAsync(
            "pl",
            fileName: "project.md",
            id: "project.my-project",
            sourceType: "project",
            sourceSlug: "my-project");

        // Act
        var documents = await _loader.LoadPublicAsync(
            _knowledgeBasePath);

        // Assert
        Assert.Single(documents);
        Assert.Equal("my-project", documents[0].SourceSlug);
        Assert.Equal("project", documents[0].SourceType);
    }

    private async Task<string> WriteDocumentAsync(
        string folderLanguage,
        string fileName = "profile.md",
        string id = "profile.profile",
        string? metadataLanguage = null,
        string visibility = "public",
        string sourceType = "profile",
        string? sourceSlug = null,
        bool includeTitle = true)
    {
        var lines = new List<string>
        {
            "---",
            $"id: {id}",
            $"language: {metadataLanguage ?? folderLanguage}"
        };

        if (includeTitle)
            lines.Add("title: Test document");

        lines.Add($"source_type: {sourceType}");

        if (sourceSlug is not null)
            lines.Add($"source_slug: {sourceSlug}");

        lines.Add(
            sourceType == "project"
                ? "source_path: /projekty/my-project"
                : "source_path: /o-mnie");

        lines.Add($"visibility: {visibility}");
        lines.Add("---");
        lines.Add("");
        lines.Add("# Test document");
        lines.Add("Sample Markdown content.");

        return await WriteRawAsync(
            folderLanguage,
            fileName,
            string.Join(Environment.NewLine, lines));
    }

    private async Task<string> WriteRawAsync(
        string language,
        string fileName,
        string content)
    {
        var directory = Path.Combine(
            _knowledgeBasePath,
            language);

        Directory.CreateDirectory(directory);

        var filePath = Path.Combine(directory, fileName);

        await File.WriteAllTextAsync(filePath, content);

        return filePath;
    }

    public void Dispose()
    {
        if (Directory.Exists(_temporaryDirectory))
        {
            Directory.Delete(
                _temporaryDirectory,
                recursive: true);
        }
    }

    [Fact]
    public async Task LoadPublicAsync_RealKnowledgeBase_IsValid()
    {
        // Arrange
        var directory = new DirectoryInfo(
            AppContext.BaseDirectory);

        while (directory is not null &&
               !File.Exists(Path.Combine(
                   directory.FullName,
                   "AI-Portfolio-Assistant-DotNet.slnx")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);

        var knowledgeBasePath = Path.Combine(
            directory!.FullName,
            "knowledge_base");

        // Act
        var documents = await _loader.LoadPublicAsync(
            knowledgeBasePath);

        // Assert
        Assert.NotEmpty(documents);

        Assert.Contains(
            documents,
            document => document.Language == "pl");

        Assert.Contains(
            documents,
            document => document.Language == "en");

        Assert.All(
            documents,
            document => Assert.Equal(
                "public",
                document.Visibility));
    }
}