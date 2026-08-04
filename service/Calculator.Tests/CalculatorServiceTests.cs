namespace Calculator.Tests;

public sealed class CalculatorServiceTests
{
    private readonly CalculatorService service = new();

    [Fact]
    public void Calculate_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => service.Calculate(null!));
    }

    [Theory]
    [MemberData(nameof(CalculationCases))]
    public void Calculate_ReturnsExpectedResult(decimal operand1, decimal operand2, string operation, decimal expected)
    {
        var request = new CalculationRequest
        {
            Operand1 = operand1,
            Operand2 = operand2,
            Operation = operation
        };

        var result = service.Calculate(request);

        Assert.Equal(expected, result);
    }

    public static IEnumerable<object[]> CalculationCases =>
    [
        [10m, 5m, "add", 15m],
        [10m, 5m, "subtract", 5m],
        [10m, 5m, "multiply", 50m],
        [10m, 5m, "divide", 2m],
        [10.5m, 0.25m, "add", 10.75m]
    ];

    [Fact]
    public void Calculate_WhenDividingByZero_ThrowsDivideByZeroException()
    {
        var request = new CalculationRequest
        {
            Operand1 = 10m,
            Operand2 = 0m,
            Operation = "divide"
        };

        Assert.Throws<DivideByZeroException>(() => service.Calculate(request));
    }

    [Fact]
    public void Calculate_WhenRequestIsNotValidated_ThrowsArgumentException()
    {
        var request = new CalculationRequest
        {
            Operand1 = null,
            Operand2 = 5m,
            Operation = "add"
        };

        var exception = Assert.Throws<ArgumentException>(() => service.Calculate(request));

        Assert.Equal("request", exception.ParamName);
    }

    [Fact]
    public void Calculate_WhenOperationIsUnsupported_ThrowsInvalidOperationException()
    {
        var request = new CalculationRequest
        {
            Operand1 = 10m,
            Operand2 = 5m,
            Operation = "mod"
        };

        Assert.Throws<InvalidOperationException>(() => service.Calculate(request));
    }

    [Fact]
    public void Calculate_NormalizesOperationByTrimmingAndLowercasing()
    {
        var request = new CalculationRequest
        {
            Operand1 = 10m,
            Operand2 = 5m,
            Operation = "  ADD  "
        };

        var result = service.Calculate(request);

        Assert.Equal(15m, result);
    }
}