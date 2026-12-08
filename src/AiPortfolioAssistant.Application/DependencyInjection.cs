using AiPortfolioAssistant.Application.Abstractions.KnowledgeBase;
using AiPortfolioAssistant.Application.KnowledgeBase;
using AiPortfolioAssistant.Application.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiPortfolioAssistant.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<RagOptions>()
            .Bind(configuration.GetRequiredSection(
                RagOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IKnowledgeDocumentChunker, MarkdownDocumentChunker>();

        return services;
    }
}