# Testowanie i jakość oprogramowania

Rozwiązania z laboratoriów w C# (.NET 10, MSTest).

## Lab 1 — Testy jednostkowe i TDD

| Zadanie | Implementacja | Testy | Przypadki |
| --- | --- | --- | ---: |
| 1.1 Dodawanie dwóch liczb | [Calculator](Lab01.Core/Calculator.cs) | [CalculatorTests](Lab01.Tests/CalculatorTests.cs) | 6 |
| 1.2 Długość hasła od 6 do 13 znaków | [PasswordValidator](Lab01.Core/PasswordValidator.cs) | [PasswordValidatorTests](Lab01.Tests/PasswordValidatorTests.cs) | 6 |
| 1.3 Walidacja boków i pole trójkąta ze wzoru Herona | [Triangle](Lab01.Core/Triangle.cs) | [TriangleTests](Lab01.Tests/TriangleTests.cs) | 14 |

## Lab 2 — Testy czarnoskrzynkowe przyznawania kredytu

[Implementacja](Lab02.Core/LoanService.cs) · [Testy MSTest](Lab02.Tests/LoanServiceTests.cs)

Przyjmujemy dochód w pełnych złotych. Przy dokładnie 5000 zł zakładamy odmowę, ponieważ opis zadania nie rozstrzyga tego przypadku. Osoba z innym kredytem otrzymuje nowy dopiero po przekroczeniu 20 000 zł.

### Klasy równoważności i wartości brzegowe

Każdy dochód sprawdzamy dla obu wartości `hasLoan`. Daje to 6 przypadków dla reprezentantów klas i 12 dla wartości przy progach.

| Klasa dochodu | Reprezentant | Wartości przy progach w tej klasie | Bez kredytu | Z kredytem |
| --- | ---: | --- | --- | --- |
| K1 · do 5000 | 3000 | 4999, 5000 | odmowa | odmowa |
| K2 · 5001–20000 | 7777 | 5001, 19999, 20000 | przyznanie | odmowa |
| K3 · od 20001 | 30000 | 20001 | przyznanie | przyznanie |

### Tablica decyzyjna

| Warunki i akcja | R1 | R2 | R3 | R4 | R5 | R6 |
| --- | --- | --- | --- | --- | --- | --- |
| Dochód | K1 | K1 | K2 | K2 | K3 | K3 |
| Inny kredyt | N | T | N | T | N | T |
| Przyznanie | N | N | T | N | T | T |

Łączymy R1 z R2 oraz R5 z R6. W tych parach posiadanie kredytu nie wpływa na decyzję, więc oznaczamy je kreską. Dla każdej z czterech reguł wybieramy jeden test.

| Reguła | Dochód | Inny kredyt | Przyznanie | Dane testowe (income, hasLoan, expected) |
| --- | --- | --- | --- | --- |
| R1′ | K1 | – | N | 3000, false, false |
| R3 | K2 | N | T | 7777, false, true |
| R4 | K2 | T | N | 7777, true, false |
| R5′ | K3 | – | T | 30000, true, true |

## Uruchamianie testów

Po zainstalowaniu .NET 10 SDK uruchom w katalogu repozytorium

```sh
dotnet test SoftwareTesting.slnx
```

W Visual Studio otwórz plik `SoftwareTesting.slnx` i wybierz **Test → Uruchom wszystkie testy**.
