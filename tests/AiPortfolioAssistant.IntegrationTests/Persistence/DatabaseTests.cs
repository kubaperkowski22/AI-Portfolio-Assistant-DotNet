using AiPortfolioAssistant.Infrastructure.Persistence;
using AiPortfolioAssistant.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AiPortfolioAssistant.IntegrationTests.Persistence;

[Collection(PostgreSqlCollection.Name)]
public sealed class DatabaseTests(
    PostgreSqlFixture fixture)
{
    [Fact]
    public async Task Database_HasPgVectorMigrationApplied()
    {
        // Arrange
        await using var scope =
            fixture.Factory.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        // Act
        var migrations = await dbContext.Database
            .GetAppliedMigrationsAsync();

        // Assert
        Assert.Contains(
            migrations,
            migration => migration.EndsWith("_EnablePgVector"));
    }

    [Fact]
    public async Task PgVector_CalculatesCosineDistance()
    {
        // Arrange
        await using var scope =
            fixture.Factory.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        // Act
        var distance = await dbContext.Database
            .SqlQueryRaw<double>(
                """
                SELECT '[1,0,0]'::vector
                       <=> '[0,1,0]'::vector AS "Value"
                """)
            .SingleAsync();

        // Assert
        Assert.Equal(1.0, distance, precision: 6);
    }
}