using System.Diagnostics.CodeAnalysis;

namespace Calculator;

[ExcludeFromCodeCoverage]
public sealed record CalculationResponse(decimal Operand1, decimal Operand2, string Operation, decimal Result);