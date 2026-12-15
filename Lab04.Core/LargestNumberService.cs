namespace Lab04.Core;

public class LargestNumberService
{
    // 4.3 · Oryginał z Lab 4. Zachowaj go do porównania.
    public int FindLargest(int a, int b, int c)
    {
        int largest;
        if (a >= b && a >= c)
        {
            largest = a;
        }
        else if (b >= a && b >= c)
        {
            largest = b;
        }
        else
        {
            largest = c;
        }

        return largest; // 4.5 · Miejsce na warunkowy punkt przerwania.
    }

    // M1 · Odwrócenie porównania a z b.
    public int FindLargestM1(int a, int b, int c)
    {
        int largest;
        if (a <= b && a >= c)
        {
            largest = a;
        }
        else if (b >= a && b >= c)
        {
            largest = b;
        }
        else
        {
            largest = c;
        }

        return largest;
    }

    // M2 · Odwrócenie porównania a z c.
    public int FindLargestM2(int a, int b, int c)
    {
        int largest;
        if (a >= b && a <= c)
        {
            largest = a;
        }
        else if (b >= a && b >= c)
        {
            largest = b;
        }
        else
        {
            largest = c;
        }

        return largest;
    }

    // M3 · Odwrócenie porównania b z a.
    public int FindLargestM3(int a, int b, int c)
    {
        int largest;
        if (a >= b && a >= c)
        {
            largest = a;
        }
        else if (b <= a && b >= c)
        {
            largest = b;
        }
        else
        {
            largest = c;
        }

        return largest;
    }

    // 4.4 · P1 zmienia każdy wynik, a P2 tylko wyniki większe niż 5.
    public int FindLargestWithPerturbation1(int a, int b, int c)
    {
        int result = FindLargest(a, b, c);
        return Perturb1(result);
    }

    public int FindLargestWithPerturbation2(int a, int b, int c)
    {
        int result = FindLargest(a, b, c);
        return Perturb2(result);
    }

    private static int Perturb1(int result) => result + 1;

    private static int Perturb2(int result) => result > 5 ? result + 1 : result;
}
