using AiPortfolioAssistant.Application.Abstractions.AI;
using AiPortfolioAssistant.Application.AI;
using AiPortfolioAssistant.Infrastructure.Options;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;

namespace AiPortfolioAssistant.Infrastructure.AI;

public sealed class OpenAiEmbeddingService : IEmbeddingService
{
    private readonly EmbeddingClient _client;
    private readonly OpenAiOptions _options;

    public OpenAiEmbeddingService(
        IOptions<OpenAiOptions> options)
    {
        _options = options.Value;

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException(
                "OpenAI API key is not configured.");
        }

        _client = new EmbeddingClient(
            _options.EmbeddingModel,
            _options.ApiKey);
    }

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        var normalizedText =
            EmbeddingVectorValidator.NormalizeInput(text);

        using var timeoutCts =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken);

        timeoutCts.CancelAfter(
            TimeSpan.FromSeconds(_options.TimeoutSeconds));

        var generationOptions = new EmbeddingGenerationOptions
        {
            Dimensions = _options.EmbeddingDimensions
        };

        try
        {
            OpenAIEmbedding embedding =
                await _client.GenerateEmbeddingAsync(
                    normalizedText,
                    generationOptions,
                    timeoutCts.Token);

            return EmbeddingVectorValidator.ValidateResult(
                embedding.ToFloats(),
                _options.EmbeddingDimensions);
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                "OpenAI embedding request exceeded the timeout.");
        }
    }
}