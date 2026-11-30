using MerchShopP41.Models.ForTest;

namespace MerchShopP41.Tests;

public class CalculatorUnitTest
{
    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        // Arrange
        var calculator = new Calculator();

        var expectations = new List<(int a, int b, int expected)>
        {
            (5, 3, 8), // 5 + 3 = 8
            (10, 15, 25), // 10 + 15 = 25
            (-2, 7, 5), // -2 + 7 = 5
            (0, 0, 0), // 0 + 0 = 0
            (-5, -3, -8) // -5 + -3 = -8
        };

        expectations.ForEach(exp =>
        {
            // Act
            var result = calculator.Add(exp.a, exp.b);
            // Assert
            Assert.Equal(exp.expected, result);
        });
    }
}
