using Nauka01.Core;

namespace Nauka01.Testy
{
    [TestClass]
    public class Test1
    {
        #region zad.1

        [TestMethod]
        [DataRow(9, "Good morning.")]
        [DataRow(10, "Good day.")]
        [DataRow(11, "Good day.")]
        [DataRow(17, "Good day.")]
        [DataRow(18, "Good evening.")]
        [DataRow(19, "Good evening.")]
        public void Testy_analiza_wartosci_brzegowych(int time, string expectedGreeting)
        {
            // Arrange
            var greeter = new Greeter();

            // Act
            var actualGreeting = greeter.Hello(time);

            // Assert
            Assert.AreEqual(expectedGreeting, actualGreeting);
        }

        #endregion

        #region zad.2
        [TestMethod]
        [DataRow(9, "Good morning.")]
        [DataRow(13, "Good day.")]
        [DataRow(21, "Good evening.")]

        public void Testy_testowanie_decyzji(int time, string expectedGreeting)
        {
            // Arrange
            var greeter = new Greeter();

            // Act
            var actualGreeting = greeter.Hello(time);

            // Assert
            Assert.AreEqual(expectedGreeting, actualGreeting);
        }

        #endregion

        #region zad.3

        // Uruchamiam 8 różnych przypadków z zadań 1 i 2 (9 występuje w obu).
        // Oczekiwane powitania pozostają takie jak dla oryginalnej metody Hello.
        // Test, który przechodzi na oryginale i zawodzi na mutancie, zabija mutanta.
        // M1 wykrywa 9, M2 wykrywają 10, 11, 13 i 17, a M3 wykrywają 9, 18, 19 i 21.
        // Wynik: 3/3 mutantów zabitych (100%). Nie trzeba dodawać przypadków.
        // Dla samych tych mutacji wystarczą 9 (M1 i M3) i 13 (M2).
        // Pozostałe wartości można pominąć tylko w tej analizie. W zadaniach 1 i 2
        // zachowuję pełne zestawy dla analizy brzegów i pokrycia decyzji.

        [TestMethod]
        [DataRow(9, "Good morning.")]
        [DataRow(10, "Good day.")]
        [DataRow(11, "Good day.")]
        [DataRow(17, "Good day.")]
        [DataRow(18, "Good evening.")]
        [DataRow(19, "Good evening.")]
        [DataRow(13, "Good day.")]
        [DataRow(21, "Good evening.")]
        public void Testy_mutacja_instrukcji_1(int time, string expectedGreeting)
        {
            // Arrange
            var greeter = new Greeter();

            // Act
            var actualGreeting = greeter.Hello_mutacja1(time);

            // Assert
            Assert.AreEqual(expectedGreeting, actualGreeting);
        }

        [TestMethod]
        [DataRow(9, "Good morning.")]
        [DataRow(10, "Good day.")]
        [DataRow(11, "Good day.")]
        [DataRow(17, "Good day.")]
        [DataRow(18, "Good evening.")]
        [DataRow(19, "Good evening.")]
        [DataRow(13, "Good day.")]
        [DataRow(21, "Good evening.")]
        public void Testy_mutacja_instrukcji_2(int time, string expectedGreeting)
        {
            // Arrange
            var greeter = new Greeter();

            // Act
            var actualGreeting = greeter.Hello_mutacja2(time);

            // Assert
            Assert.AreEqual(expectedGreeting, actualGreeting);
        }

        [TestMethod]
        [DataRow(9, "Good morning.")]
        [DataRow(10, "Good day.")]
        [DataRow(11, "Good day.")]
        [DataRow(17, "Good day.")]
        [DataRow(18, "Good evening.")]
        [DataRow(19, "Good evening.")]
        [DataRow(13, "Good day.")]
        [DataRow(21, "Good evening.")]
        public void Testy_mutacja_instrukcji_3(int time, string expectedGreeting)
        {
            // Arrange
            var greeter = new Greeter();

            // Act
            var actualGreeting = greeter.Hello_mutacja3(time);

            // Assert
            Assert.AreEqual(expectedGreeting, actualGreeting);
        }

        #endregion
    }
}
