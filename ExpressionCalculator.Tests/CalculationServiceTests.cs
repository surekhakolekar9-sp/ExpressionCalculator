namespace ExpressionCalculator.Tests;

using ExpressionCalculator.Api.Models;
using ExpressionCalculator.Api.Services;
using Moq;

public class CalculationServiceTests
{
    [Fact]
    public void Calculate_WithValidRequest_ReturnsCorrectResponse()
    {
        // Arrange
        var mockEvaluator = new Mock<IExpressionEvaluator>();
        mockEvaluator.Setup(e => e.Evaluate("4+5*2")).Returns(14);

        var service = new CalculationService(mockEvaluator.Object);
        var request = new EvaluationRequest { Expression = "4+5*2" };

        // Act
        var response = service.Calculate(request);

        // Assert
        Assert.NotNull(response);
        Assert.Equal("4+5*2", response.Expression);
        Assert.Equal(14, response.Result);
        mockEvaluator.Verify(e => e.Evaluate("4+5*2"), Times.Once);
    }

    [Fact]
    public void Calculate_WithNullRequest_ThrowsArgumentNullException()
    {
        // Arrange
        var mockEvaluator = new Mock<IExpressionEvaluator>();
        var service = new CalculationService(mockEvaluator.Object);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => service.Calculate(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Calculate_WithEmptyExpression_ThrowsArgumentException(string expression)
    {
        // Arrange
        var mockEvaluator = new Mock<IExpressionEvaluator>();
        var service = new CalculationService(mockEvaluator.Object);
        var request = new EvaluationRequest { Expression = expression };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.Calculate(request));
    }

    [Fact]
    public void Calculate_WithMultipleOperations_CallsEvaluatorOnce()
    {
        // Arrange
        var mockEvaluator = new Mock<IExpressionEvaluator>();
        mockEvaluator.Setup(e => e.Evaluate("1+2*3-4/2")).Returns(5);

        var service = new CalculationService(mockEvaluator.Object);
        var request = new EvaluationRequest { Expression = "1+2*3-4/2" };

        // Act
        var response = service.Calculate(request);

        // Assert
        Assert.Equal(5, response.Result);
        mockEvaluator.Verify(e => e.Evaluate("1+2*3-4/2"), Times.Once);
    }
}
