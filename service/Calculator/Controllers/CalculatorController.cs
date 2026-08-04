using Microsoft.AspNetCore.Mvc;

namespace Calculator.Controllers;

[ApiController]
[Route("api/calculator")]
public sealed class CalculatorController : ControllerBase
{
    private readonly ICalculatorService calculatorService;

    public CalculatorController(ICalculatorService calculatorService)
    {
        this.calculatorService = calculatorService;
    }

    /// <summary>
    /// Calculates the result of a single arithmetic operation.
    /// </summary>
    /// <param name="request">The operands and operation to execute.</param>
    /// <returns>The original operands, operation, and calculated result.</returns>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(CalculationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<CalculationResponse> Calculate([FromBody] CalculationRequest request)
    {
        try
        {
            var result = calculatorService.Calculate(request);

            return Ok(new CalculationResponse(
                request.Operand1!.Value,
                request.Operand2!.Value,
                request.Operation!.Trim().ToLowerInvariant(),
                result));
        }
        catch (DivideByZeroException)
        {
            return BadRequest(new ErrorResponse("DIVIDE_BY_ZERO", "Division by zero is not allowed."));
        }
        catch (InvalidOperationException)
        {
            return BadRequest(new ErrorResponse("UNSUPPORTED_OPERATION", "Operation must be one of add, subtract, multiply, or divide."));
        }
    }
}