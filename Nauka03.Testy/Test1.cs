using Nauka03.Core;

namespace Nauka03.Testy
{
    [TestClass]
    public class Test1
    {
        #region zad.1

        // Zastosowano podział na klasy równoważności.
        // K1: amount < 0                    => -1
        // K2: 0 <= amount < 100             => 0
        // K3: 100 <= amount < 200           => 10
        // K4: 200 <= amount < 500 bez karty => 10
        // K5: 200 <= amount < 500 z kartą   => 15
        // K6: amount >= 500                 => 20
        //
        // Wybrano po jednym reprezentancie każdej klasy.
        // Posiadanie karty wpływa na wynik wyłącznie dla kwot od 200 do 499 zł.

        [TestMethod]
        [DataRow(-30, false, -1)]
        [DataRow(30, false, 0)]
        [DataRow(113, false, 10)]
        [DataRow(215, false, 10)]
        [DataRow(215, true, 15)]
        [DataRow(550, false, 20)]
        public void Testy_podzial_na_klasy_rownowaznosci(int amount, bool hasCard, int expectedDiscount)
        {
            // Arrange
            var discountCalculator = new DiscountCalculator();

            // Act
            var discount = discountCalculator.CalculateDiscount(amount, hasCard);

            // Assert
            Assert.AreEqual(expectedDiscount, discount);
        }
        #endregion

        #region zad.2
        // Dla każdej decyzji dobrano parę przypadków dających kolejno true i false.
        // W1 (amount < 0)             – kwoty -5 i 5
        // W2 (amount >= 500)          – kwoty 530 i 300
        // W3 (amount >= 200 && hasCard) – kwota 215 z kartą i bez karty
        // W4 (amount >= 100)          – kwoty 150 i 75
        // Każda para dociera do swojej decyzji mimo wcześniejszych instrukcji return.
        // Pokrycie wynosi 8/8 wyników decyzji. Wystarczy też 5 przypadków
        // z poniższej listy – -5, 530, 215 z kartą, 150 i 75.
        [TestMethod]
        [DataRow(-5, false, -1)]
        [DataRow(5, false, 0)]
        [DataRow(530, false, 20)]
        [DataRow(300, false, 10)]
        [DataRow(215, true, 15)]
        [DataRow(215, false, 10)]
        [DataRow(150, false, 10)]
        [DataRow(75, false, 0)]
        public void Testy_testowanie_decyzji(int amount, bool hasCard, int expectedDiscount)
        {
            // Arrange
            var discountCalculator = new DiscountCalculator();

            // Act
            var discount = discountCalculator.CalculateDiscount(amount, hasCard);

            // Assert
            Assert.AreEqual(expectedDiscount, discount);
        }
        #endregion

        #region zad.3
        // Każdy mutant zmienia jeden operator porównania w oryginalnej metodzie.
        // Każdy mutant otrzymuje 12 różnych przypadków z zadań 1 i 2.
        // Oba warianty dla 215 zł występują w obu zestawach, więc każdy wykonujemy raz.
        // Zachowujemy wyniki oczekiwane dla oryginału. Jedna nieudana asercja zabija mutanta.
        //
        // M1 (< 0 na > 0) wykryło 12/12 przypadków, M2 (>= 500 na <= 500) wykryło 10/12,
        // a M3 (>= 100 na <= 100) wykryło 7/12. Zabito wszystkie trzy mutanty.
        // Sam przypadek (150, false) wykrywa wszystkie trzy zmiany. Oryginał zwraca 10,
        // a M1, M2 i M3 kolejno -1, 20 i 0. Pozostałe przypadki można pominąć,
        // jeśli celem jest wyłącznie zabicie tych trzech mutantów.
        [TestMethod]
        [DataRow(-5, false, -1)]
        [DataRow(5, false, 0)]
        [DataRow(530, false, 20)]
        [DataRow(300, false, 10)]
        [DataRow(215, true, 15)]
        [DataRow(215, false, 10)]
        [DataRow(150, false, 10)]
        [DataRow(75, false, 0)]
        [DataRow(-30, false, -1)]
        [DataRow(30, false, 0)]
        [DataRow(113, false, 10)]
        [DataRow(550, false, 20)]
        public void Testy_testowanie_decyzji_mutacja1(int amount, bool hasCard, int expectedDiscount)
        {
            // Arrange
            var discountCalculator = new DiscountCalculator();

            // Act
            var discount = discountCalculator.CalculateDiscount_mutacja1(amount, hasCard);

            // Assert
            Assert.AreEqual(expectedDiscount, discount);
        }

        [TestMethod]
        [DataRow(-5, false, -1)]
        [DataRow(5, false, 0)]
        [DataRow(530, false, 20)]
        [DataRow(300, false, 10)]
        [DataRow(215, true, 15)]
        [DataRow(215, false, 10)]
        [DataRow(150, false, 10)]
        [DataRow(75, false, 0)]
        [DataRow(-30, false, -1)]
        [DataRow(30, false, 0)]
        [DataRow(113, false, 10)]
        [DataRow(550, false, 20)]
        public void Testy_testowanie_decyzji_mutacja2(int amount, bool hasCard, int expectedDiscount)
        {
            // Arrange
            var discountCalculator = new DiscountCalculator();

            // Act
            var discount = discountCalculator.CalculateDiscount_mutacja2(amount, hasCard);

            // Assert
            Assert.AreEqual(expectedDiscount, discount);
        }

        [TestMethod]
        [DataRow(-5, false, -1)]
        [DataRow(5, false, 0)]
        [DataRow(530, false, 20)]
        [DataRow(300, false, 10)]
        [DataRow(215, true, 15)]
        [DataRow(215, false, 10)]
        [DataRow(150, false, 10)]
        [DataRow(75, false, 0)]
        [DataRow(-30, false, -1)]
        [DataRow(30, false, 0)]
        [DataRow(113, false, 10)]
        [DataRow(550, false, 20)]
        public void Testy_testowanie_decyzji_mutacja3(int amount, bool hasCard, int expectedDiscount)
        {
            // Arrange
            var discountCalculator = new DiscountCalculator();

            // Act
            var discount = discountCalculator.CalculateDiscount_mutacja3(amount, hasCard);

            // Assert
            Assert.AreEqual(expectedDiscount, discount);
        }
        #endregion
    }
}
