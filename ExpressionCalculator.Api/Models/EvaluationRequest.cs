namespace ExpressionCalculator.Api.Models;

/// <summary>
/// Represents a request to evaluate a mathematical expression.
/// </summary>
public class EvaluationRequest
{
    /// <summary>
    /// The mathematical expression to evaluate.
    /// Example: "4+5*2"
    /// </summary>
    public required string Expression { get; set; }
}
