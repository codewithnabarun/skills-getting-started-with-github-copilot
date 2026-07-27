namespace Calculator;

public sealed class CalculatorService : ICalculatorService
{
    public decimal Calculate(CalculationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!request.Operand1.HasValue || !request.Operand2.HasValue || string.IsNullOrWhiteSpace(request.Operation))
        {
            throw new ArgumentException("The request must be validated before calculation.", nameof(request));
        }

        var operand1 = request.Operand1.Value;
        var operand2 = request.Operand2.Value;
        var operation = request.Operation.Trim().ToLowerInvariant();

        return operation switch
        {
            "add" => operand1 + operand2,
            "subtract" => operand1 - operand2,
            "multiply" => operand1 * operand2,
            "divide" when operand2 == 0 => throw new DivideByZeroException("Division by zero is not allowed."),
            "divide" => operand1 / operand2,
            _ => throw new InvalidOperationException("Unsupported operation.")
        };
    }
}