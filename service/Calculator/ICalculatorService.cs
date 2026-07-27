namespace Calculator;

public interface ICalculatorService
{
    decimal Calculate(CalculationRequest request);
}