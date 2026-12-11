namespace ExpressionCalculator.Api.Models;

/// <summary>
/// Represents an error response.
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// The error message describing what went wrong.
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    /// Optional error code for categorizing the error.
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// Optional details about the error.
    /// </summary>
    public string? Details { get; set; }
}
