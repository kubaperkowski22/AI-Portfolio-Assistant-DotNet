using AiPortfolioAssistant.Domain.Entities;

namespace AiPortfolioAssistant.UnitTests.Domain;

public sealed class KnowledgeDocumentTests
{
    [Theory]
    [InlineData("pl")]
    [InlineData("en")]
    public void Constructor_WithValidLanguage_CreatesDocument(
        string language)
    {
        var document = CreateDocument(language: language);

        Assert.Equal(language, document.Language);
        Assert.Equal("profile.profile", document.Id);
        Assert.Equal("public", document.Visibility);
    }

    [Theory]
    [InlineData("de")]
    [InlineData("PL")]
    public void Constructor_WithInvalidLanguage_ThrowsException(
        string language)
    {
        Assert.Throws<ArgumentException>(
            () => CreateDocument(language: language));
    }

    [Fact]
    public void Constructor_ProjectWithoutSlug_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => CreateDocument(sourceType: "project"));
    }

    [Fact]
    public void Constructor_NonProjectWithSlug_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => CreateDocument(
                sourceType: "profile",
                sourceSlug: "my-project"));
    }

    [Fact]
    public void Constructor_WithDraftVisibility_CreatesDocument()
    {
        var document = CreateDocument(visibility: "draft");

        Assert.Equal("draft", document.Visibility);
    }

    [Fact]
    public void Constructor_WithInvalidSourcePath_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => CreateDocument(sourcePath: "o-mnie"));
    }

    private static KnowledgeDocument CreateDocument(
        string language = "pl",
        string sourceType = "profile",
        string? sourceSlug = null,
        string visibility = "public",
        string sourcePath = "/o-mnie")
    {
        return new KnowledgeDocument(
            id: "profile.profile",
            language: language,
            title: "Professional Profile",
            sourceType: sourceType,
            sourceSlug: sourceSlug,
            sourcePath: sourcePath,
            visibility: visibility,
            content: "Software engineer experienced in .NET.",
            filePath: "knowledge_base/pl/profile.md");
    }
}