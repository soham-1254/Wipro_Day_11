using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class CalculatorTests
{
    [TestMethod]
    public void Multiply_ShouldReturnCorrectResult()
    {
        // Arrange
        var calc = new Calculator();

        // Act
        int result = calc.Multiply(2, 6);

        // Assert
        Assert.AreEqual(12, result);
    }

    [TestMethod]
    public void Add_ShouldReturnCorrectSum()
    {
        // Arrange
        var calc = new Calculator();

        // Act
        int result = calc.Add(2, 3);

        // Assert
        Assert.AreEqual(5, result);
    }
}