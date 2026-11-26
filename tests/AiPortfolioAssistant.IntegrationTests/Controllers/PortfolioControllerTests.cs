using System.Net;
using AiPortfolioAssistant.IntegrationTests.Fixtures;

namespace AiPortfolioAssistant.IntegrationTests.Controllers;

[Collection(PostgreSqlCollection.Name)]
public sealed class PortfolioControllerTests(
    PostgreSqlFixture fixture)
{
    [Theory]
    [InlineData("/o-mnie?lang=pl", "pl")]
    [InlineData("/o-mnie?lang=en", "en")]
    [InlineData("/projekty?lang=en", "en")]
    [InlineData("/projekty/ai-portfolio-assistant?lang=en", "en")]
    [InlineData("/kontakt?lang=pl", "pl")]
    [InlineData("/chat?lang=en", "en")]
    public async Task GetPage_ReturnsHtml(
        string url,
        string language)
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response = await client.GetAsync(url);

        var html = await response.Content
            .ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            "text/html",
            response.Content.Headers.ContentType?.MediaType);

        Assert.Contains(
            $"lang=\"{language}\"",
            html);
    }

    [Fact]
    public async Task Index_RedirectsToAboutPage()
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response = await client.GetAsync("/");

        // Assert
        Assert.Equal(
            HttpStatusCode.Found,
            response.StatusCode);

        Assert.Equal(
            "/o-mnie?lang=pl",
            response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task GetPage_WithUnsupportedLanguage_FallsBackToPolish()
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response = await client.GetAsync(
            "/o-mnie?lang=invalid");

        var html = await response.Content
            .ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("lang=\"pl\"", html);
    }

    [Fact]
    public async Task ProjectDetail_WithUnknownSlug_ReturnsNotFound()
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response = await client.GetAsync(
            "/projekty/nonexistent-project");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Theory]
    [InlineData("/static/css/style.css")]
    [InlineData("/static/js/chat.js")]
    public async Task GetStaticFile_ReturnsOk(string url)
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response = await client.GetAsync(url);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}