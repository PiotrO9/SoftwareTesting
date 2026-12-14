# Testowanie i jakość oprogramowania

Rozwiązania z laboratoriów w C# (.NET 10, MSTest).

## Lab 1 — Testy jednostkowe i TDD

| Zadanie | Implementacja | Testy | Przypadki |
| --- | --- | --- | ---: |
| 1.1 Dodawanie dwóch liczb | [Calculator](Lab01.Core/Calculator.cs) | [CalculatorTests](Lab01.Tests/CalculatorTests.cs) | 6 |
| 1.2 Długość hasła od 6 do 13 znaków | [PasswordValidator](Lab01.Core/PasswordValidator.cs) | [PasswordValidatorTests](Lab01.Tests/PasswordValidatorTests.cs) | 6 |
| 1.3 Walidacja boków i pole trójkąta ze wzoru Herona | [Triangle](Lab01.Core/Triangle.cs) | [TriangleTests](Lab01.Tests/TriangleTests.cs) | 14 |

## Uruchamianie testów

Po zainstalowaniu .NET 10 SDK uruchom w katalogu repozytorium

```sh
dotnet test SoftwareTesting.slnx
```

W Visual Studio otwórz plik `SoftwareTesting.slnx` i wybierz **Test → Uruchom wszystkie testy**.
