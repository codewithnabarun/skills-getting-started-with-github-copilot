using Calculator.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Tests;

public sealed class ControllerAndModelTests
{
    [Fact]
    public void CalculatorController_Calculate_ReturnsOkWithResponsePayload()
    {
        var controller = new CalculatorController(new SuccessfulCalculatorService(42m));
        var request = new CalculationRequest
        {
            Operand1 = 20m,
            Operand2 = 22m,
            Operation = "  ADD  "
        };

        var actionResult = controller.Calculate(request);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var payload = Assert.IsType<CalculationResponse>(okResult.Value);
        Assert.Equal(20m, payload.Operand1);
        Assert.Equal(22m, payload.Operand2);
        Assert.Equal("add", payload.Operation);
        Assert.Equal(42m, payload.Result);
    }

    [Fact]
    public void CalculatorController_Calculate_WhenDivideByZero_ReturnsBadRequest()
    {
        var controller = new CalculatorController(new ThrowingCalculatorService(new DivideByZeroException()));
        var request = new CalculationRequest { Operand1 = 1m, Operand2 = 0m, Operation = "divide" };

        var actionResult = controller.Calculate(request);

        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);
        Assert.Equal("DIVIDE_BY_ZERO", error.ErrorCode);
    }

    [Fact]
    public void CalculatorController_Calculate_WhenUnsupportedOperation_ReturnsBadRequest()
    {
        var controller = new CalculatorController(new ThrowingCalculatorService(new InvalidOperationException()));
        var request = new CalculationRequest { Operand1 = 1m, Operand2 = 2m, Operation = "mod" };

        var actionResult = controller.Calculate(request);

        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        var error = Assert.IsType<ErrorResponse>(badRequest.Value);
        Assert.Equal("UNSUPPORTED_OPERATION", error.ErrorCode);
    }

    [Fact]
    public void TestController_Get_ReturnsExpectedMessage()
    {
        var controller = new TestController();

        ActionResult<string> response = controller.Get();

        Assert.Equal("Test endpoint is working!", response.Value);
    }

    [Fact]
    public void WeatherForecastController_Get_ReturnsFiveRowsWithExpectedRanges()
    {
        var controller = new WeatherForecastController();

        var forecast = controller.Get().ToArray();

        Assert.Equal(5, forecast.Length);
        Assert.All(forecast, item =>
        {
            Assert.InRange(item.TemperatureC, -20, 54);
            Assert.False(string.IsNullOrWhiteSpace(item.Summary));
        });
    }

    [Fact]
    public void WeatherForecast_TemperatureF_ConvertsFromCelsius()
    {
        var forecast = new WeatherForecast { TemperatureC = 0 };

        Assert.Equal(32, forecast.TemperatureF);
    }

    [Fact]
    public void CalculationResponse_RecordStoresValues()
    {
        var response = new CalculationResponse(1m, 2m, "add", 3m);

        Assert.Equal(1m, response.Operand1);
        Assert.Equal(2m, response.Operand2);
        Assert.Equal("add", response.Operation);
        Assert.Equal(3m, response.Result);
    }

    [Fact]
    public void ErrorResponse_RecordStoresValues()
    {
        var response = new ErrorResponse("ERR", "Something went wrong");

        Assert.Equal("ERR", response.ErrorCode);
        Assert.Equal("Something went wrong", response.Message);
    }

    private sealed class SuccessfulCalculatorService(decimal result) : ICalculatorService
    {
        public decimal Calculate(CalculationRequest request) => result;
    }

    private sealed class ThrowingCalculatorService(Exception exception) : ICalculatorService
    {
        public decimal Calculate(CalculationRequest request) => throw exception;
    }
}
