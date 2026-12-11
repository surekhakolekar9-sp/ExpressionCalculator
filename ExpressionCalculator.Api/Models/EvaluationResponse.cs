namespace ExpressionCalculator.Api.Models;

/// <summary>
/// Represents the response from evaluating a mathematical expression.
/// </summary>
public class EvaluationResponse
{
    /// <summary>
    /// The original expression that was evaluated.
    /// </summary>
    public required string Expression { get; set; }

    /// <summary>
    /// The calculated result of the expression.
    /// </summary>
    public required decimal Result { get; set; }
}
