using System.Net;
using System.Text.Json;
using AiPortfolioAssistant.IntegrationTests.Fixtures;

namespace AiPortfolioAssistant.IntegrationTests.Controllers;

[Collection(PostgreSqlCollection.Name)]
public sealed class InfoControllerTests(
    PostgreSqlFixture fixture)
{
    [Fact]
    public async Task GetInfo_ReturnsApplicationInformation()
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response =
            await client.GetAsync("/api/info");

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            "AI-Portfolio-Assistant-DotNet",
            document.RootElement
                .GetProperty("name")
                .GetString());

        Assert.Equal(
            "1.0.0",
            document.RootElement
                .GetProperty("version")
                .GetString());
    }
}