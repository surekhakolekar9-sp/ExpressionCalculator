namespace ExpressionCalculator.Tests;

using ExpressionCalculator.Api.Exceptions;
using ExpressionCalculator.Api.Interfaces;
using ExpressionCalculator.Api.Services;

public class ExpressionEvaluatorTests
{
    private readonly IExpressionEvaluator _evaluator;

    public ExpressionEvaluatorTests()
    {
        _evaluator = new ExpressionEvaluator();
    }

    #region Operator Precedence Tests

    [Theory]
    [InlineData("4+5*2", 14)]
    [InlineData("2*3+4", 10)]
    [InlineData("10-2*3", 4)]
    [InlineData("2+3*4-1", 13)]
    public void Evaluate_WithMultiplicationAndAddition_RespectsPrecedence(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("4+5/2", 6.5)]
    [InlineData("10/2+3", 8)]
    [InlineData("10-6/2", 7)]
    public void Evaluate_WithDivisionAndAddition_RespectsPrecedence(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2*3*4", 24)]
    [InlineData("100/2/5", 10)]
    public void Evaluate_WithSamePrecedence_EvaluatesLeftToRight(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Decimal Division Tests

    [Theory]
    [InlineData("4+5/2", 6.5)]
    [InlineData("1/2", 0.5)]
    [InlineData("3/2", 1.5)]
    [InlineData("10/4", 2.5)]
    public void Evaluate_WithDivision_ReturnsFractionalResult(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Multiple Operators Tests

    [Theory]
    [InlineData("1+2+3+4+5", 15)]
    [InlineData("10-1-2-3", 4)]
    [InlineData("2*3*4", 24)]
    [InlineData("100/2/5", 10)]
    [InlineData("1+2*3-4/2", 5)]
    public void Evaluate_WithMultipleOperators_EvaluatesCorrectly(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Division by Zero Tests

    [Theory]
    [InlineData("1/0")]
    [InlineData("10+5/0")]
    [InlineData("0/0")]
    public void Evaluate_WithDivisionByZero_ThrowsException(string expression)
    {
        // Act & Assert
        var exception = Assert.Throws<ExpressionEvaluationException>(() => _evaluator.Evaluate(expression));
        Assert.Contains("Division by zero", exception.Message);
    }

    #endregion

    #region Empty and Invalid Input Tests

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void Evaluate_WithEmptyExpression_ThrowsException(string expression)
    {
        // Act & Assert
        var exception = Assert.Throws<ExpressionEvaluationException>(() => _evaluator.Evaluate(expression));
        Assert.Contains("empty", exception.Message, System.StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region Invalid Character Tests

    [Theory]
    [InlineData("4+5#2")]
    [InlineData("4@5")]
    [InlineData("4&5")]
    [InlineData("4+5%2")]
    [InlineData("a+b")]
    public void Evaluate_WithInvalidCharacters_ThrowsException(string expression)
    {
        // Act & Assert
        var exception = Assert.Throws<ExpressionEvaluationException>(() => _evaluator.Evaluate(expression));
        Assert.Contains("Invalid", exception.Message);
    }

    #endregion

    #region Consecutive Operators Tests

    [Theory]
    [InlineData("4++5")]
    [InlineData("4+-5")]
    [InlineData("4*/5")]
    [InlineData("++5")]
    public void Evaluate_WithConsecutiveOperators_ThrowsException(string expression)
    {
        // Act & Assert
        var exception = Assert.Throws<ExpressionEvaluationException>(() => _evaluator.Evaluate(expression));
        Assert.NotNull(exception.Message);
    }

    #endregion

    #region Operator at Start or End Tests

    [Theory]
    [InlineData("+4")]
    [InlineData("-4")]
    [InlineData("*4")]
    [InlineData("/4")]
    [InlineData("4+")]
    [InlineData("4-")]
    [InlineData("4*")]
    [InlineData("4/")]
    public void Evaluate_WithOperatorAtStartOrEnd_ThrowsException(string expression)
    {
        // Act & Assert
        var exception = Assert.Throws<ExpressionEvaluationException>(() => _evaluator.Evaluate(expression));
        Assert.NotNull(exception);
    }

    #endregion

    #region Negative Result Tests

    [Theory]
    [InlineData("1-2", -1)]
    [InlineData("5-10", -5)]
    [InlineData("10-20", -10)]
    [InlineData("1-2-3", -4)]
    public void Evaluate_WithSubtraction_ReturnsNegativeResult(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Large Numbers Tests

    [Theory]
    [InlineData("1000000+2000000", 3000000)]
    [InlineData("999999999+1", 1000000000)]
    [InlineData("1000000*1000", 1000000000)]
    public void Evaluate_WithLargeNumbers_ComputesCorrectly(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Simple Expressions Tests

    [Theory]
    [InlineData("5", 5)]
    [InlineData("0", 0)]
    [InlineData("123", 123)]
    public void Evaluate_WithSingleNumber_ReturnsThatNumber(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1+1", 2)]
    [InlineData("10-3", 7)]
    [InlineData("4*5", 20)]
    [InlineData("20/4", 5)]
    public void Evaluate_WithSimpleExpression_ReturnsCorrectResult(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Whitespace Tests

    [Theory]
    [InlineData("4 + 5", 9)]
    [InlineData("4 + 5 * 2", 14)]
    [InlineData("  4  +  5  ", 9)]
    [InlineData("4\t+\t5", 9)]
    public void Evaluate_WithWhitespace_IgnoresAndEvaluatesCorrectly(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Complex Expressions Tests

    [Theory]
    [InlineData("1+2*3+4", 11)]
    [InlineData("100/10+5*2", 20)]
    [InlineData("50-10*2+5", 35)]
    [InlineData("2+3*4-5/2", 11.5)]
    public void Evaluate_WithComplexExpression_ReturnsCorrectResult(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }


    #endregion

    #region Zero Operations Tests

    [Theory]
    [InlineData("0+5", 5)]
    [InlineData("5+0", 5)]
    [InlineData("0*5", 0)]
    [InlineData("5*0", 0)]
    [InlineData("0/5", 0)]
    [InlineData("0-0", 0)]
    public void Evaluate_WithZeroOperand_ReturnsCorrectResult(string expression, decimal expected)
    {
        // Act
        var result = _evaluator.Evaluate(expression);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion
}
