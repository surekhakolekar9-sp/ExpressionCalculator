namespace ExpressionCalculator.Api.Services;

using ExpressionCalculator.Api.Interfaces;
using ExpressionCalculator.Api.Models;

/// <summary>
/// Service for handling calculation operations.
/// Provides high-level calculation functionality using the expression evaluator.
/// </summary>
public class CalculationService
{
    private readonly IExpressionEvaluator _evaluator;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculationService"/> class.
    /// </summary>
    /// <param name="evaluator">The expression evaluator to use for calculations.</param>
    public CalculationService(IExpressionEvaluator evaluator)
    {
        _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
    }

    /// <summary>
    /// Evaluates a mathematical expression from the request and returns the response.
    /// </summary>
    /// <param name="request">The evaluation request containing the expression.</param>
    /// <returns>The evaluation response with the expression and calculated result.</returns>
    public EvaluationResponse Calculate(EvaluationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Expression))
        {
            throw new ArgumentException("Expression cannot be empty or whitespace.", nameof(request.Expression));
        }

        var result = _evaluator.Evaluate(request.Expression);

        return new EvaluationResponse
        {
            Expression = request.Expression,
            Result = result
        };
    }
}
