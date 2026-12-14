
using Lab9.Core;

namespace Lab9.Tests;

public class UnitTest1
{
    private readonly Calculator calculator = new Calculator();

    [Fact]
    public void Add_ReturnsCorrectResult()
    {
        Assert.Equal(15, calculator.Add(10, 5));
    }

    [Fact]
    public void Subtract_ReturnsCorrectResult()
    {
        Assert.Equal(5, calculator.Subtract(10, 5));
    }

    [Fact]
    public void Multiply_ReturnsCorrectResult()
    {
        Assert.Equal(50, calculator.Multiply(10, 5));
    }

    [Fact]
    public void Divide_ReturnsCorrectResult()
    {
        Assert.Equal(2, calculator.Divide(10, 5));
    }

    [Fact]
    public void Divide_ByZero_ThrowsException()
    {
        Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));
    }
}
