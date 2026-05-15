using Calculator;

namespace Calculator.Tests;

public class UnitTest1
{
    [Fact]
    public void Add_ReturnsCorrectResult()
    {
        var service = new CalculatorService();

        var result = service.Add(2, 3);

        Assert.Equal(5, result);
    }
}