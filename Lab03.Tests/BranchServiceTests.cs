using Lab03.Core;

namespace Lab03.Tests;

[TestClass]
public sealed class BranchServiceTests
{
    // 3.2 · PDF s. 2. Każdy if raz wykonuje swój blok i raz go pomija.
    [TestMethod]
    [DataRow(4, 10, "A+B is Large")] // Pierwszy if: true, drugi: false
    [DataRow(6, 3, "A is Large")]    // Pierwszy if: false, drugi: true
    public void Evaluate_BranchCoverage(int a, int b, string expected)
    {
        // Arrange
        var service = new BranchService();

        // Act
        string result = service.Evaluate(a, b);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
