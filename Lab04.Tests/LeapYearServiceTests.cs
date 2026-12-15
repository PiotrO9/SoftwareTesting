using Lab04.Core;

namespace Lab04.Tests;

[TestClass]
public sealed class LeapYearServiceTests
{
    // 4.1 · Te same przypadki dla oryginału i trzech mutacji instrukcji.
    [TestMethod]
    [DataRow(2000, true)]
    [DataRow(2016, true)]
    [DataRow(2017, false)]
    public void IsLeapYear_Original(int year, bool expected)
    {
        // Arrange
        var service = new LeapYearService();

        // Act
        var result = service.IsLeapYear(year);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(2000, true)]
    [DataRow(2016, true)]
    [DataRow(2017, false)]
    public void IsLeapYear_Mutant1(int year, bool expected)
    {
        // Arrange
        var service = new LeapYearService();

        // Act
        var result = service.IsLeapYearM1(year);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(2000, true)]
    [DataRow(2016, true)]
    [DataRow(2017, false)]
    public void IsLeapYear_Mutant2(int year, bool expected)
    {
        // Arrange
        var service = new LeapYearService();

        // Act
        var result = service.IsLeapYearM2(year);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(2000, true)]
    [DataRow(2016, true)]
    [DataRow(2017, false)]
    public void IsLeapYear_Mutant3(int year, bool expected)
    {
        // Arrange
        var service = new LeapYearService();

        // Act
        var result = service.IsLeapYearM3(year);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
