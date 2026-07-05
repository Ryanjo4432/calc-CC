using CalcApp;

namespace CalcApp.Tests;

public class CalculatorTests
{
    private readonly Calculator _calc = new();

    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        Assert.Equal(5, _calc.Add(2, 3));
    }

    [Fact]
    public void Subtract_TwoNumbers_ReturnsDifference()
    {
        Assert.Equal(6, _calc.Subtract(10, 4));
    }

    [Fact]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        Assert.Equal(42, _calc.Multiply(6, 7));
    }

    [Fact]
    public void Divide_TwoNumbers_ReturnsQuotient()
    {
        Assert.Equal(4, _calc.Divide(20, 5));
    }

    [Fact]
    public void Divide_ByZero_ThrowsException()
    {
        Assert.Throws<DivideByZeroException>(() => _calc.Divide(10, 0));
    }
}
