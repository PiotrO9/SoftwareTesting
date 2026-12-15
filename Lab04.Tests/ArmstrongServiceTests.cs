using Lab04.Core;

namespace Lab04.Tests;

[TestClass]
public sealed class ArmstrongServiceTests
{
    // 4.2 · Oryginał i mutanty sprawdzamy na tych samych danych.
    [TestMethod]
    [DataRow(153, true)]
    [DataRow(154, false)]
    [DataRow(0, true)]
    public void IsArmstrong_Original(int number, bool expected)
    {
        // Arrange
        var service = new ArmstrongService();

        // Act
        var result = service.IsArmstrong(number);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(153, true)]
    [DataRow(154, false)]
    [DataRow(0, true)]
    public void IsArmstrong_Mutant1(int number, bool expected)
    {
        // Arrange
        var service = new ArmstrongService();

        // Act
        var result = service.IsArmstrongM1(number);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(153, true)]
    [DataRow(154, false)]
    [DataRow(0, true)]
    public void IsArmstrong_Mutant2(int number, bool expected)
    {
        // Arrange
        var service = new ArmstrongService();

        // Act
        var result = service.IsArmstrongM2(number);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(153, true)]
    [DataRow(154, false)]
    [DataRow(0, true)]
    public void IsArmstrong_Mutant3(int number, bool expected)
    {
        // Arrange
        var service = new ArmstrongService();

        // Act
        var result = service.IsArmstrongM3(number);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
