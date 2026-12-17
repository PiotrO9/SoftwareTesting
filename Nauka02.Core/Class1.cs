namespace Nauka02.Core
{
    public class MathUtilities
    {
        public int LeastCommonMultiple(int a, int b)
        {
            int ans = a > b ? a : b;

            while (true)
            {
                if (ans % a == 0 && ans % b == 0) {
                    break;
                }

                ans++;
            }

            return ans;
        }

        public int LeastCommonMultiple_modyfikacja1(int a, int b)
        {
            int ans = a > b ? a : b;

            while (false) // Zmiana true na false
            {
                if (ans % a == 0 && ans % b == 0)
                {
                    break;
                }

                ans++;
            }

            return ans;
        }

        public int LeastCommonMultiple_modyfikacja2(int a, int b)
        {
            int ans = a > b ? a : b;

            while (true)
            {
                if (ans % a == 1 && ans % b == 0) // Zmiana warunku z == 0 na == 1
                {
                    break;
                }

                ans++;
            }

            return ans;
        }

        public int LeastCommonMultiple_modyfikacja3(int a, int b)
        {
            int ans = a > b ? a : b;

            while (true)
            {
                if (ans % a == 0 && ans % b == 1) // Zmiana warunku z == 0 na == 1
                {
                    break;
                }

                ans++;
            }

            return ans;
        }
    }
}
