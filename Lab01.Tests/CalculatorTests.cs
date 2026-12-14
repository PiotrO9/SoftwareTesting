using Lab01.Core;

namespace Lab01.Tests
{
    [TestClass]
    public sealed class CalculatorTests
    {
        [TestMethod]
        public void Add_TwoPositiveNumbers_ReturnsSum()
        {
            // Arrange
            int a = 2;
            int b = 3;

            int wynik = 5;

            var calculator = new Calculator();

            // Act
            int result = calculator.Add(a, b);

            // Assert
            Assert.AreEqual(wynik, result);
        }

        [TestMethod]
        [DataRow(2, 3, 5)]
        [DataRow(0, 0, 0)]
        [DataRow(-2, -3, -5)]
        [DataRow(-2, 2, 0)]
        [DataRow(10, 0, 10)]
        public void Add_VariousNumbers_ReturnsSum(int a, int b, int expected)
        {
            // Arrange
            var calculator = new Calculator();

            // Act
            int result = calculator.Add(a, b);

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
