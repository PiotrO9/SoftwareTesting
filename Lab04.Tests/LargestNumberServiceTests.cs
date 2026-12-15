using Lab04.Core;

namespace Lab04.Tests;

[TestClass]
public sealed class LargestNumberServiceTests
{
    // 4.3 · W PT2 remis b i c maskuje M3. W PT4 tylko b jest największe.
    [TestMethod]
    [DataRow(1, 2, 3, 3)]
    [DataRow(1, 3, 3, 3)]
    [DataRow(3, 2, 1, 3)]
    [DataRow(1, 5, 3, 5)]
    [DataRow(1, 6, 3, 6)] // PT5 z zadania 4.4
    public void FindLargest_Original(int a, int b, int c, int expected)
    {
        // Arrange
        var service = new LargestNumberService();

        // Act
        var result = service.FindLargest(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(1, 2, 3, 3)]
    [DataRow(1, 3, 3, 3)]
    [DataRow(3, 2, 1, 3)]
    [DataRow(1, 5, 3, 5)]
    public void FindLargest_Mutant1(int a, int b, int c, int expected)
    {
        // Arrange
        var service = new LargestNumberService();

        // Act
        var result = service.FindLargestM1(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(1, 2, 3, 3)]
    [DataRow(1, 3, 3, 3)]
    [DataRow(3, 2, 1, 3)]
    [DataRow(1, 5, 3, 5)]
    public void FindLargest_Mutant2(int a, int b, int c, int expected)
    {
        // Arrange
        var service = new LargestNumberService();

        // Act
        var result = service.FindLargestM2(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Mutation")]
    [DataRow(1, 2, 3, 3)]
    [DataRow(1, 3, 3, 3)]
    [DataRow(3, 2, 1, 3)]
    [DataRow(1, 5, 3, 5)]
    public void FindLargest_Mutant3(int a, int b, int c, int expected)
    {
        // Arrange
        var service = new LargestNumberService();

        // Act
        var result = service.FindLargestM3(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }

    // 4.4 · PT1–PT4 wykrywają tylko P1. PT5 wykrywa też P2.
    [TestMethod]
    [TestCategory("Perturbation")]
    [DataRow(1, 2, 3, 3)]
    [DataRow(1, 3, 3, 3)]
    [DataRow(3, 2, 1, 3)]
    [DataRow(1, 5, 3, 5)]
    [DataRow(1, 6, 3, 6)]
    public void FindLargest_Perturbation1(int a, int b, int c, int expected)
    {
        // Arrange
        var service = new LargestNumberService();

        // Act
        var result = service.FindLargestWithPerturbation1(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [TestCategory("Perturbation")]
    [DataRow(1, 2, 3, 3)]
    [DataRow(1, 3, 3, 3)]
    [DataRow(3, 2, 1, 3)]
    [DataRow(1, 5, 3, 5)]
    [DataRow(1, 6, 3, 6)]
    public void FindLargest_Perturbation2(int a, int b, int c, int expected)
    {
        // Arrange
        var service = new LargestNumberService();

        // Act
        var result = service.FindLargestWithPerturbation2(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }

    // 4.5 · Najpierw uruchom pięć przypadków bez ingerencji w wynik.
    // Na return largest w FindLargest ustaw warunek: a == 1 && b == 5 && c == 3.
    // Debuguj tylko tę metodę testową. W PT4 zmień largest z 5 na 100 i wznów (F5).
    // Tylko PT4 powinien zgłosić niezgodność. Po ćwiczeniu wyłącz punkt przerwania.
    [TestMethod]
    [TestCategory("RuntimeFaultInjection")]
    [DataRow(1, 2, 3, 3)]
    [DataRow(1, 3, 3, 3)]
    [DataRow(3, 2, 1, 3)]
    [DataRow(1, 5, 3, 5)]
    [DataRow(1, 6, 3, 6)]
    public void FindLargest_RuntimeFaultInjection(int a, int b, int c, int expected)
    {
        // Arrange
        var service = new LargestNumberService();

        // Act
        var result = service.FindLargest(a, b, c);

        // Assert
        Assert.AreEqual(expected, result);
    }
}
