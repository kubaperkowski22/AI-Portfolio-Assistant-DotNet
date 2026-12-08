using AiPortfolioAssistant.Application.AI;
using AiPortfolioAssistant.Infrastructure.AI;
using AiPortfolioAssistant.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace AiPortfolioAssistant.UnitTests.AI;

public sealed class EmbeddingVectorValidatorTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void NormalizeInput_EmptyText_ThrowsException(
        string text)
    {
        Assert.Throws<ArgumentException>(
            () => EmbeddingVectorValidator.NormalizeInput(text));
    }

    [Fact]
    public void NormalizeInput_TrimsWhitespace()
    {
        var result = EmbeddingVectorValidator.NormalizeInput(
            "  ASP.NET Core  ");

        Assert.Equal("ASP.NET Core", result);
    }

    [Fact]
    public void ValidateResult_ValidVector_ReturnsValues()
    {
        float[] values = [1f, 0.5f, -0.5f];

        var result = EmbeddingVectorValidator.ValidateResult(
            values,
            expectedDimensions: 3);

        Assert.Equal(values, result);
    }

    [Fact]
    public void ValidateResult_WrongDimensions_ThrowsException()
    {
        float[] values = [1f, 0.5f];

        Assert.Throws<InvalidDataException>(() =>
            EmbeddingVectorValidator.ValidateResult(
                values,
                expectedDimensions: 1536));
    }

    [Fact]
    public void ValidateResult_WithNaN_ThrowsException()
    {
        float[] values = [1f, float.NaN];

        Assert.Throws<InvalidDataException>(() =>
            EmbeddingVectorValidator.ValidateResult(values, 2));
    }

    [Fact]
    public void ValidateResult_WithInfinity_ThrowsException()
    {
        float[] values = [1f, float.PositiveInfinity];

        Assert.Throws<InvalidDataException>(() =>
            EmbeddingVectorValidator.ValidateResult(values, 2));
    }

    [Fact]
    public void ValidateResult_ZeroVector_ThrowsException()
    {
        float[] values = new float[1536];

        Assert.Throws<InvalidDataException>(() =>
            EmbeddingVectorValidator.ValidateResult(values, 1536));
    }

    [Fact]
    public void EmbeddingService_MissingApiKey_ThrowsException()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new OpenAiOptions
        {
            EmbeddingModel = "text-embedding-3-small",
            EmbeddingDimensions = 1536,
            ChatModel = "test-model",
            MaxOutputTokens = 800,
            TimeoutSeconds = 60
        });

        Assert.Throws<InvalidOperationException>(() =>
            new OpenAiEmbeddingService(options));
    }
}