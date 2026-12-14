using Lab03.Core;

namespace Lab03.Tests;

[TestClass]
public sealed class McdcServiceTests
{
    // 3.5 · PDF s. 3. W każdej parze zmienia się tylko jeden warunek i wynik decyzji.
    // A: PT1 i PT2, B: PT2 i PT3, C: PT3 i PT4.
    [TestMethod]
    [DataRow(false, true, false, false)] // PT1
    [DataRow(true, true, false, true)]   // PT2
    [DataRow(true, false, false, false)] // PT3
    [DataRow(true, false, true, true)]   // PT4
    public void Evaluate_Mcdc(bool a, bool b, bool c, bool expected)
    {
        // Arrange
        var service = new McdcService();

        // Act
        bool result = service.Evaluate(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
