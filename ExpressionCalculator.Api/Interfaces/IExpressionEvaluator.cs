namespace ExpressionCalculator.Api.Interfaces;

/// <summary>
/// Interface for evaluating mathematical expressions.
/// Implementations must handle standard operator precedence and left-to-right evaluation.
/// </summary>
public interface IExpressionEvaluator
{
    /// <summary>
    /// Evaluates a mathematical expression and returns the result.
    /// </summary>
    /// <param name="expression">The mathematical expression to evaluate (e.g., "4+5*2")</param>
    /// <returns>The calculated result as a decimal</returns>
    /// <exception cref="Exceptions.ExpressionEvaluationException">Thrown when the expression is invalid or cannot be evaluated</exception>
    decimal Evaluate(string expression);
}
