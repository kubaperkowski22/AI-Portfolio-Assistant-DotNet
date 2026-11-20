using AiPortfolioAssistant.IntegrationTests.Fixtures;
using Microsoft.Extensions.Options;

namespace AiPortfolioAssistant.IntegrationTests.Configuration;

[Collection(PostgreSqlCollection.Name)]
public sealed class OptionsValidationTests(
    PostgreSqlFixture fixture)
{
    [Fact]
    public async Task Startup_WithInvalidRagOptions_ThrowsValidationException()
    {
        // Arrange
        await using var factory = new PortfolioApiFactory(
            fixture.ConnectionString,
            new Dictionary<string, string?>
            {
                ["Rag:TopK"] = "0"
            });

        // Act & Assert
        var exception = Assert.Throws<OptionsValidationException>(
            () =>
            {
                using var client = factory.CreateHttpsClient();
            });

        Assert.Contains("TopK", exception.Message);
    }

    [Fact]
    public async Task Startup_WithMissingConnectionString_ThrowsValidationException()
    {
        // Arrange
        await using var factory = new PortfolioApiFactory(
            string.Empty);

        // Act & Assert
        var exception = Assert.Throws<OptionsValidationException>(
            () =>
            {
                using var client = factory.CreateHttpsClient();
            });

        Assert.Contains(
            "DefaultConnection",
            exception.Message);
    }
}