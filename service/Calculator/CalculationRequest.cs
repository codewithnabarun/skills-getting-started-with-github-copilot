using System.ComponentModel.DataAnnotations;

namespace Calculator;

public sealed class CalculationRequest : IValidatableObject
{
    private const int MaxDecimalPlaces = 4;

    private static readonly HashSet<string> AllowedOperations = new(StringComparer.OrdinalIgnoreCase)
    {
        "add",
        "subtract",
        "multiply",
        "divide"
    };

    public decimal? Operand1 { get; init; }

    public decimal? Operand2 { get; init; }

    public string? Operation { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Operand1.HasValue)
        {
            yield return new ValidationResult("Operand1 is required.", new[] { nameof(Operand1) });
        }
        else if (HasTooManyDecimalPlaces(Operand1.Value))
        {
            yield return new ValidationResult("Operand1 supports a maximum of 4 decimal places.", new[] { nameof(Operand1) });
        }

        if (!Operand2.HasValue)
        {
            yield return new ValidationResult("Operand2 is required.", new[] { nameof(Operand2) });
        }
        else if (HasTooManyDecimalPlaces(Operand2.Value))
        {
            yield return new ValidationResult("Operand2 supports a maximum of 4 decimal places.", new[] { nameof(Operand2) });
        }

        if (string.IsNullOrWhiteSpace(Operation))
        {
            yield return new ValidationResult("Operation is required.", new[] { nameof(Operation) });
            yield break;
        }

        if (!AllowedOperations.Contains(Operation.Trim()))
        {
            yield return new ValidationResult("Operation must be one of add, subtract, multiply, or divide.", new[] { nameof(Operation) });
        }
    }

    private static bool HasTooManyDecimalPlaces(decimal value)
    {
        var bits = decimal.GetBits(value);
        var scale = (bits[3] >> 16) & 0x7F;
        return scale > MaxDecimalPlaces;
    }
}