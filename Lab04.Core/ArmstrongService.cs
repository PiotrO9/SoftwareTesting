namespace Lab04.Core;

public class ArmstrongService
{
    // 4.2 · Oryginał z Lab 4. Zachowaj go do porównania.
    public bool IsArmstrong(int number)
    {
        int sum = 0;
        int temp = number;
        while (temp > 0)
        {
            int digit = temp % 10;
            sum += (int)Math.Pow(digit, 3);
            temp /= 10;
        }

        return number == sum;
    }

    // M1 · Początkowa suma zmieniona z 0 na 1.
    public bool IsArmstrongM1(int number)
    {
        int sum = 1;
        int temp = number;
        while (temp > 0)
        {
            int digit = temp % 10;
            sum += (int)Math.Pow(digit, 3);
            temp /= 10;
        }

        return number == sum;
    }

    // M2 · Dzielnik w operacji modulo zmieniony z 10 na 9.
    public bool IsArmstrongM2(int number)
    {
        int sum = 0;
        int temp = number;
        while (temp > 0)
        {
            int digit = temp % 9;
            sum += (int)Math.Pow(digit, 3);
            temp /= 10;
        }

        return number == sum;
    }

    // M3 · Dzielnik w dzieleniu całkowitym zmieniony z 10 na 11.
    public bool IsArmstrongM3(int number)
    {
        int sum = 0;
        int temp = number;
        while (temp > 0)
        {
            int digit = temp % 10;
            sum += (int)Math.Pow(digit, 3);
            temp /= 11;
        }

        return number == sum;
    }
}
