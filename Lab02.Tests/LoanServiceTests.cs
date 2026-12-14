using Lab02.Core;

namespace Lab02.Tests;

[TestClass]
public sealed class LoanServiceTests
{
    // Przyjmujemy odmowę przy dochodzie równym 5000 zł.
    [TestMethod]
    [DataRow(3000, true, false)]
    [DataRow(3000, false, false)]
    [DataRow(7777, true, false)]
    [DataRow(7777, false, true)]
    [DataRow(30000, true, true)]
    [DataRow(30000, false, true)]
    public void CanGetLoan_EquivalenceClasses_ReturnsExpectedDecision(
        int income, bool hasLoan, bool expected)
    {
        // Arrange
        var service = new LoanService();

        // Act
        bool result = service.CanGetLoan(income, hasLoan);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow(4999, true, false)]
    [DataRow(4999, false, false)]
    [DataRow(5000, true, false)]
    [DataRow(5000, false, false)]
    [DataRow(5001, true, false)]
    [DataRow(5001, false, true)]
    [DataRow(19999, true, false)]
    [DataRow(19999, false, true)]
    [DataRow(20000, true, false)]
    [DataRow(20000, false, true)]
    [DataRow(20001, true, true)]
    [DataRow(20001, false, true)]
    public void CanGetLoan_BoundaryValues_ReturnsExpectedDecision(
        int income, bool hasLoan, bool expected)
    {
        // Arrange
        var service = new LoanService();

        // Act
        bool result = service.CanGetLoan(income, hasLoan);

        // Assert
        Assert.AreEqual(expected, result);
    }

    // W R1' i R5' wybieramy po jednym z dwóch równoważnych wariantów hasLoan.
    [TestMethod]
    [DataRow(3000, false, false)]  // R1'
    [DataRow(7777, false, true)]   // R3
    [DataRow(7777, true, false)]   // R4
    [DataRow(30000, true, true)]   // R5'
    public void CanGetLoan_DecisionTable_ReturnsExpectedDecision(
        int income, bool hasLoan, bool expected)
    {
        // Arrange
        var service = new LoanService();

        // Act
        bool result = service.CanGetLoan(income, hasLoan);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
