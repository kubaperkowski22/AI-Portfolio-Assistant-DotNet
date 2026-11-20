using System.Net;
using AiPortfolioAssistant.IntegrationTests.Fixtures;
using Npgsql;

namespace AiPortfolioAssistant.IntegrationTests.HealthChecks;

[Collection(PostgreSqlCollection.Name)]
public sealed class HealthCheckTests(
    PostgreSqlFixture fixture)
{
    [Fact]
    public async Task Liveness_WhenApplicationIsRunning_ReturnsHealthy()
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response =
            await client.GetAsync("/health/live");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            "Healthy",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Readiness_WhenDatabaseIsAvailable_ReturnsHealthy()
    {
        // Arrange
        using var client =
            fixture.Factory.CreateHttpsClient();

        // Act
        using var response =
            await client.GetAsync("/health/ready");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            "Healthy",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task HealthChecks_WhenDatabaseIsUnavailable_ReturnExpectedStatuses()
    {
        // Arrange
        var connectionStringBuilder =
            new NpgsqlConnectionStringBuilder(
                fixture.ConnectionString)
            {
                Database = "nonexistent_database",
                Timeout = 3
            };

        await using var factory = new PortfolioApiFactory(
            connectionStringBuilder.ConnectionString);

        using var client = factory.CreateHttpsClient();

        // Act
        using var liveness =
            await client.GetAsync("/health/live");

        using var readiness =
            await client.GetAsync("/health/ready");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            liveness.StatusCode);

        Assert.Equal(
            HttpStatusCode.ServiceUnavailable,
            readiness.StatusCode);
    }
}