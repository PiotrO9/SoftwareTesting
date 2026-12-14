using Lab03.Core;

namespace Lab03.Tests;

[TestClass]
public sealed class ConditionServiceTests
{
    // 3.4 · PDF s. 3. Sprawdź każdy warunek składowy. Uwzględnij skróconą ocenę wyrażeń.
    [TestMethod]
    [DataRow(5, 5, "valid input")]
    [DataRow(5, 20, "invalid input")]
    [DataRow(0, 10, "invalid input")] // Pierwszy warunek jest fałszywy, więc drugi jest pomijany.
    public void CheckFirst_ConditionCoverage(int num1, int num2, string expected)
    {
        // Arrange
        var service = new ConditionService();

        // Act
        string result = service.CheckFirst(num1, num2);

        // Assert
        Assert.AreEqual(expected, result);
    }

    // 3.4 · PDF s. 3. Sprawdź każdy warunek składowy. Uwzględnij skróconą ocenę wyrażeń.
    [TestMethod]
    [DataRow(7, 9, "invalid input")]  // true || ... pomija drugi warunek, suma >= 15.
    [DataRow(0, 5, "valid input")]    // Ocenione warunki: false, true, true.
    [DataRow(0, 10, "invalid input")] // (false || false) pomija sprawdzenie sumy.
    public void CheckSecond_ConditionCoverage(int num1, int num2, string expected)
    {
        // Arrange
        var service = new ConditionService();

        // Act
        string result = service.CheckSecond(num1, num2);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
