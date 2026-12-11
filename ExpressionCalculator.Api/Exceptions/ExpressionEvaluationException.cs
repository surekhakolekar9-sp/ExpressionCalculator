namespace ExpressionCalculator.Api.Exceptions;

/// <summary>
/// Thrown when an expression evaluation fails due to invalid input or logic errors.
/// </summary>
public class ExpressionEvaluationException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionEvaluationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ExpressionEvaluationException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionEvaluationException"/> class with an inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ExpressionEvaluationException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
