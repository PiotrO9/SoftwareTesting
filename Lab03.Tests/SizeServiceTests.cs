using Lab03.Core;

namespace Lab03.Tests;

[TestClass]
public sealed class SizeServiceTests
{
    // 3.1 · PDF s. 1–2. Każdy case oraz default wykonuje osobną instrukcję return.
    [TestMethod]
    [DataRow(29, "Small")]
    [DataRow(42, "Medium")]
    [DataRow(44, "Large")]
    [DataRow(48, "Extra Large")]
    [DataRow(100, "Unknown")]
    public void GetSize_StatementCoverage(int number, string expected)
    {
        // Arrange
        var service = new SizeService();

        // Act
        string result = service.GetSize(number);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
