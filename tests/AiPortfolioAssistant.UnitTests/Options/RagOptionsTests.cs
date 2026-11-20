using System.ComponentModel.DataAnnotations;
using AiPortfolioAssistant.Application.Options;

namespace AiPortfolioAssistant.UnitTests.Options;

public sealed class RagOptionsTests
{
    [Theory]
    [InlineData(8, 2)]
    [InlineData(1, 0)]
    [InlineData(50, 2)]
    public void Validate_WithValidValues_ReturnsTrue(
        int topK,
        int previousUserMessages)
    {
        // Arrange
        var options = new RagOptions
        {
            TopK = topK,
            PreviousUserMessages = previousUserMessages
        };

        // Act
        var isValid = Validator.TryValidateObject(
            options,
            new ValidationContext(options),
            new List<ValidationResult>(),
            validateAllProperties: true);

        // Assert
        Assert.True(isValid);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(51, 2)]
    [InlineData(8, -1)]
    [InlineData(8, 3)]
    public void Validate_WithInvalidValues_ReturnsFalse(
        int topK,
        int previousUserMessages)
    {
        // Arrange
        var options = new RagOptions
        {
            TopK = topK,
            PreviousUserMessages = previousUserMessages
        };

        // Act
        var isValid = Validator.TryValidateObject(
            options,
            new ValidationContext(options),
            new List<ValidationResult>(),
            validateAllProperties: true);

        // Assert
        Assert.False(isValid);
    }
}