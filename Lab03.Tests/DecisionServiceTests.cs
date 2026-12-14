using Lab03.Core;

namespace Lab03.Tests;

[TestClass]
public sealed class DecisionServiceTests
{
    // 3.3 · PDF s. 2–3. Obie decyzje przyjmują po dwa różne wyniki.
    [TestMethod]
    [DataRow(40, 70, "IT IS COMPLETED")]     // z > 100: true, x > 50: false
    [DataRow(60, 20, "IT IS NOT COMPLETED")] // z > 100: false, x > 50: true
    public void Evaluate_DecisionCoverage(int x, int y, string expected)
    {
        // Arrange
        var service = new DecisionService();

        // Act
        string result = service.Evaluate(x, y);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
