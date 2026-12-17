using Mono.CompilerServices.SymbolWriter;
using Nauka02.Core;

namespace Nauka02.Testy
{
    [TestClass]
    public sealed class Test1
    {
        #region zad.1
        // Zadanie 1 - Testy czarnoskrzynkowe
        // Technika: tablice decyzyjne
        // Założenie: a i b są dodatnimi liczbami całkowitymi.
        //
        // Warunki:             R1    R2    R3    R4
        // a % b == 0           T     T     F     F
        // b % a == 0           T     F     T     F
        // ------------------------------------------
        // a                    4     6     3     3
        // b                    4     2     6     7
        // Oczekiwane NWW       4     6     6     21
        //
        // Dla każdej reguły dobrano jeden przypadek testowy.

        [TestMethod]
        [DataRow(4, 4, 4, DisplayName = "R1 = T, T")]
        [DataRow(6, 2, 6, DisplayName = "R2 = T, F")]
        [DataRow(3, 6, 6, DisplayName = "R3 = F, T")]
        [DataRow(3, 7, 21, DisplayName = "R4 = F, F")]
        public void Test_tablice_decyzji(int a, int b, int expected)
        {
            // Arrange
            var mathUtilities = new MathUtilities();

            // Act
            var result = mathUtilities.LeastCommonMultiple(a, b);

            // Assert
            Assert.AreEqual(expected, result);
        }
        #endregion

        #region zad.2
        // Zadanie 2 - Testy białoskrzynkowe, pokrycie instrukcji.
        // Ponownie używam danych z R4. Początkowe ans = 7 nie dzieli się przez 3,
        // więc pętla wykonuje ans++ aż do 21. Wtedy wykonują się break i return.
        // Ten przypadek pozwala wykonać każdą instrukcję metody co najmniej raz.

        [TestMethod]
        [DataRow(3, 7, 21, DisplayName = "Zad. 2 - Pokrycie instrukcji dla NWW(3, 7)")]
        public void Test_pokrycie_instrukcji(int a, int b, int expected)
        {
            // Arrange
            var mathUtilities = new MathUtilities();

            // Act
            var result = mathUtilities.LeastCommonMultiple(a, b);

            // Assert
            Assert.AreEqual(expected, result);
        }
        #endregion


        #region zad.3
        // Zadanie 3 - mutacja wartości. Zachowuję oczekiwany wynik oryginału.
        // R4 z tablicy decyzyjnej to też przypadek z zadania 2. NWW(3, 7) = 21.
        //
        // M1 pomija pętlę (true na false) i zwraca większy argument, czyli 7.
        // M2 wymaga reszty 1 przy dzieleniu przez a. Już 7 % 3 = 1 i 7 % 7 = 0.
        // M3 wymaga reszty 1 przy dzieleniu przez b. Pierwsze pasujące ans to 15,
        // bo 15 % 3 = 0 i 15 % 7 = 1.
        //
        // Dlaczego pomijam R1–R3 tylko w testach mutantów?
        // Dla (4, 4), (6, 2) i (3, 6) większy argument jest już NWW, więc M1
        // zwraca poprawny wynik. W M2 i M3 pętla nigdy nie dochodzi do break.
        // Obie liczby mają wspólny dzielnik d > 1. Warunki wymagałyby, żeby
        // zarówno ans, jak i ans - 1 dzieliły się przez d, co jest niemożliwe.
        //
        // R4 przechodzi na oryginale i wykrywa wszystkie trzy mutacje (3/3).
        // Trzy nieudane asercje są oczekiwane. Dodatkowe przypadki są zbędne
        // do zabicia tych mutantów. W zadaniu 1 zachowuję wszystkie cztery reguły.

        [TestMethod]
        [DataRow(3, 7, 21, DisplayName = "M1 - R4 - NWW(3, 7) = 21")]
        public void Test_mutacja_wartosci_1(int a, int b, int expected)
        {
            // Arrange
            var mathUtilities = new MathUtilities();

            // Act
            var result = mathUtilities.LeastCommonMultiple_modyfikacja1(a, b);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow(3, 7, 21, DisplayName = "M2 - R4 - NWW(3, 7) = 21")]
        public void Test_mutacja_wartosci_2(int a, int b, int expected)
        {
            // Arrange
            var mathUtilities = new MathUtilities();

            // Act
            var result = mathUtilities.LeastCommonMultiple_modyfikacja2(a, b);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow(3, 7, 21, DisplayName = "M3 - R4 - NWW(3, 7) = 21")]
        public void Test_mutacja_wartosci_3(int a, int b, int expected)
        {
            // Arrange
            var mathUtilities = new MathUtilities();

            // Act
            var result = mathUtilities.LeastCommonMultiple_modyfikacja3(a, b);

            // Assert
            Assert.AreEqual(expected, result);
        }

        #endregion
    }
}
