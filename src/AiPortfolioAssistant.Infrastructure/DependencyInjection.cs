using AiPortfolioAssistant.Infrastructure.Options;
using AiPortfolioAssistant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using AiPortfolioAssistant.Application.Abstractions.KnowledgeBase;
using AiPortfolioAssistant.Infrastructure.KnowledgeBase;
using AiPortfolioAssistant.Application.Abstractions.AI;
using AiPortfolioAssistant.Infrastructure.AI;

namespace AiPortfolioAssistant.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .BindConfiguration(DatabaseOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddDbContext<AppDbContext>(
            (serviceProvider, options) =>
            {
                var databaseOptions = serviceProvider
                    .GetRequiredService<IOptions<DatabaseOptions>>()
                    .Value;

                options.UseNpgsql(
                    databaseOptions.DefaultConnection,
                    npgsqlOptions => npgsqlOptions.UseVector());
            });

        services.AddOptions<OpenAiOptions>()
            .Bind(configuration.GetRequiredSection(
                OpenAiOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddTransient<IKnowledgeDocumentLoader, MarkdownKnowledgeDocumentLoader>();

        services.AddSingleton<IEmbeddingService, OpenAiEmbeddingService>();

        return services;
    }
}