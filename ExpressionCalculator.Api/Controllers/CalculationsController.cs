namespace ExpressionCalculator.Api.Controllers;

using ExpressionCalculator.Api.Models;
using ExpressionCalculator.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Controller for mathematical expression calculations.
/// Provides endpoints for evaluating mathematical expressions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CalculationsController : ControllerBase
{
    private readonly CalculationService _calculationService;
    private readonly ILogger<CalculationsController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculationsController"/> class.
    /// </summary>
    /// <param name="calculationService">The calculation service to use.</param>
    /// <param name="logger">The logger instance.</param>
    public CalculationsController(CalculationService calculationService, ILogger<CalculationsController> logger)
    {
        _calculationService = calculationService ?? throw new ArgumentNullException(nameof(calculationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Evaluates a mathematical expression.
    /// </summary>
    /// <param name="request">The evaluation request containing the expression</param>
    /// <returns>The evaluation response with the expression and calculated result</returns>
    /// <remarks>
    /// Example request:
    /// POST /api/calculations/evaluate
    /// {
    ///   "expression": "4+5*2"
    /// }
    /// 
    /// Example response:
    /// {
    ///   "expression": "4+5*2",
    ///   "result": 14
    /// }
    /// </remarks>
    [HttpPost("evaluate")]
    [Produces("application/json")]
    public IActionResult Evaluate([FromBody] EvaluationRequest request)
    {
        if (request == null)
        {
            _logger.LogWarning("Evaluate endpoint called with null request");
            return BadRequest(new ErrorResponse
            {
                Message = "Request body cannot be empty.",
                ErrorCode = "NULL_REQUEST"
            });
        }

        _logger.LogInformation("Evaluating expression: {Expression}", request.Expression);

        var response = _calculationService.Calculate(request);

        _logger.LogInformation("Expression evaluated successfully: {Expression} = {Result}", 
            response.Expression, response.Result);

        return Ok(response);
    }
}
