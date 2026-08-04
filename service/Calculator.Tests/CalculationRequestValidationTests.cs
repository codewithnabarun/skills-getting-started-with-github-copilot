using System.ComponentModel.DataAnnotations;

namespace Calculator.Tests;

public sealed class CalculationRequestValidationTests
{
    [Theory]
    [MemberData(nameof(ValidRequests))]
    public void Validate_AllowsSupportedRequests(decimal operand1, decimal operand2, string operation)
    {
        var request = new CalculationRequest
        {
            Operand1 = operand1,
            Operand2 = operand2,
            Operation = operation
        };

        var results = Validate(request);

        Assert.Empty(results);
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void Validate_RejectsInvalidRequests(decimal? operand1, decimal? operand2, string? operation)
    {
        var request = new CalculationRequest
        {
            Operand1 = operand1,
            Operand2 = operand2,
            Operation = operation
        };

        var results = Validate(request);

        Assert.NotEmpty(results);
    }

    public static IEnumerable<object[]> ValidRequests =>
    [
        new object[] { 10m, 5m, "add" },
        new object[] { 10.1234m, 5.5m, "divide" }
    ];

    public static IEnumerable<object[]> InvalidRequests =>
    [
        new object[] { null!, 5m, "add" },
        new object[] { 10m, null!, "add" },
        new object[] { 10m, 5m, null! },
        new object[] { 10m, 5m, "invalid" },
        new object[] { 10.12345m, 5m, "add" },
        new object[] { 10m, 5.12345m, "add" }
    ];

    private static List<ValidationResult> Validate(CalculationRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
        return results;
    }
}