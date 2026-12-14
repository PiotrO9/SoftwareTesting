using Lab03.Core;

namespace Lab03.Tests;

[TestClass]
public sealed class LoopServiceTests
{
    // 3.6 · PDF s. 3–4. Parametry to limity obu pętli i oczekiwane wartości liczników.
    [TestMethod]
    // Pętla wewnętrzna przy jednym przebiegu zewnętrznej.
    [DataRow(1, 0, 1, 0)]
    [DataRow(1, 1, 1, 1)]
    [DataRow(1, 2, 1, 2)]
    [DataRow(1, 5, 1, 5)]
    [DataRow(1, 299, 1, 299)]
    [DataRow(1, 300, 1, 300)]
    [DataRow(1, 301, 1, 301)]
    // Pętla zewnętrzna przy pięciu przebiegach wewnętrznej.
    [DataRow(0, 5, 0, 0)]
    [DataRow(2, 5, 2, 10)]
    [DataRow(3, 5, 3, 15)]
    [DataRow(199, 5, 199, 995)]
    [DataRow(200, 5, 200, 1000)]
    [DataRow(201, 5, 201, 1005)]
    public void CountIterations_LoopTesting(
        int outerLimit, int innerLimit, int expectedOuter, int expectedInner)
    {
        // Arrange
        var service = new LoopService();

        // Act
        var result = service.CountIterations(outerLimit, innerLimit);

        // Assert
        Assert.AreEqual(expectedOuter, result.Outer);
        Assert.AreEqual(expectedInner, result.Inner);
    }

    [TestMethod]
    public void CountIterations_DefaultLimits_ReturnsExpectedCounts()
    {
        var service = new LoopService();

        var result = service.CountIterations();

        Assert.AreEqual(200, result.Outer);
        Assert.AreEqual(60000, result.Inner);
    }
}
