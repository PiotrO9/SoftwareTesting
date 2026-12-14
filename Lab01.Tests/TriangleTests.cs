using Lab01.Core;

namespace Lab01.Tests
{
    [TestClass]
    public class TriangleTests
    {
        [TestMethod]
        [DataRow(2.0, 3.0, 4.0, true)]
        [DataRow(2.0, 3.0, 7.0, false)]
        [DataRow(3.0, 3.0, 5.0, true)]
        [DataRow(3.0, 3.0, 3.0, true)]
        [DataRow(2.0, 3.0, 5.0, false)]
        [DataRow(0.0, 3.0, 4.0, false)]
        [DataRow(-1.0, 3.0, 4.0, false)]
        [DataRow(7.0, 2.0, 3.0, false)]
        [DataRow(2.0, 7.0, 3.0, false)]
        public void IsValid_VariousSideLengths_ReturnsExpectedResult(
            double a, double b, double c, bool expected)
        {
            // Arrange
            var triangle = new Triangle();

            // Act
            var result = triangle.IsValid(a, b, c);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow(3.0, 4.0, 5.0, 6.0)]
        [DataRow(5.0, 12.0, 13.0, 30.0)]
        [DataRow(6.0, 8.0, 10.0, 24.0)]
        [DataRow(5.0, 5.0, 6.0, 12.0)]
        [DataRow(3.0, 3.0, 3.0, 3.897114317)]
        public void IsValid_VariousSideLengths_RetuensExpectedArea(double a, double b, double c, double expected)
        {
            // Arrange
            var triangle = new Triangle();

            // Act
            var result = triangle.CalculateArea(a, b, c);

            // Assert
            Assert.AreEqual(expected, result, 0.000001);
        }
    }
}
