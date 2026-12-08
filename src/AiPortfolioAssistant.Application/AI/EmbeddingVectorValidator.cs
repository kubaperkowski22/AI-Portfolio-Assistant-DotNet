namespace AiPortfolioAssistant.Application.AI;

public static class EmbeddingVectorValidator
{
    public static string NormalizeInput(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        return text.Trim();
    }

    public static float[] ValidateResult(
        ReadOnlyMemory<float> embedding,
        int expectedDimensions)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            expectedDimensions);

        var values = embedding.ToArray();

        if (values.Length != expectedDimensions)
        {
            throw new InvalidDataException(
                $"Invalid embedding dimensions. " +
                $"Expected {expectedDimensions}, got {values.Length}.");
        }

        if (values.Any(value => !float.IsFinite(value)))
        {
            throw new InvalidDataException(
                "Embedding contains non-finite values.");
        }

        if (values.All(value => value == 0))
        {
            throw new InvalidDataException(
                "Embedding cannot be a zero vector.");
        }

        return values;
    }
}