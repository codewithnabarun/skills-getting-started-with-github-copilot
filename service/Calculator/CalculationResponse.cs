namespace Calculator;

public sealed record CalculationResponse(decimal Operand1, decimal Operand2, string Operation, decimal Result);