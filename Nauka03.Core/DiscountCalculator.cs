namespace Nauka03.Core
{
    public class DiscountCalculator
    {
        public int CalculateDiscount(int amount, bool hasCard)
        {
            if (amount < 0)
                return -1;
            if (amount >= 500)
                return 20;
            else if (amount >= 200 && hasCard)
                return 15;
            else if (amount >= 100)
                return 10;
            else
                return 0;
        }

        public int CalculateDiscount_mutacja1(int amount, bool hasCard)
        {
            if (amount > 0) // Zmiana warunku z < 0 na > 0
                return -1;
            if (amount >= 500)
                return 20;
            else if (amount >= 200 && hasCard)
                return 15;
            else if (amount >= 100)
                return 10;
            else
                return 0;
        }

        public int CalculateDiscount_mutacja2(int amount, bool hasCard)
        {
            if (amount < 0)
                return -1;
            if (amount <= 500) // Zmiana operatora z >= na <=
                return 20;
            else if (amount >= 200 && hasCard)
                return 15;
            else if (amount >= 100)
                return 10;
            else
                return 0;
        }

        public int CalculateDiscount_mutacja3(int amount, bool hasCard)
        {
            if (amount < 0)
                return -1;
            if (amount >= 500)
                return 20;
            else if (amount >= 200 && hasCard)
                return 15;
            else if (amount <= 100) // Zmiana operatora z >= na <=
                return 10;
            else
                return 0;
        }
    }
}
