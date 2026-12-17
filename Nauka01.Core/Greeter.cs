namespace Nauka01.Core
{
    public class Greeter
    {
        public string Hello(int time)
        {
            if (time < 10)
            {
                return "Good morning.";
            }
            else if (time < 18)
            {
                return "Good day.";
            }
            else
            {
                return "Good evening.";
            }
        }

        // M1: usunięto pierwszy blok if wraz z porannym powitaniem.
        public string Hello_mutacja1(int time)
        {
            if (time < 18)
            {
                return "Good day.";
            }
            else
            {
                return "Good evening.";
            }
        }

        // M2: usunięto blok else if odpowiadający za powitanie dzienne.
        public string Hello_mutacja2(int time)
        {
            if (time < 10)
            {
                return "Good morning.";
            }
            else
            {
                return "Good evening.";
            }
        }

        // M3: zamieniono miejscami pierwszą i ostatnią instrukcję return.
        public string Hello_mutacja3(int time)
        {
            if (time < 10)
            {
                return "Good evening.";
            }
            else if (time < 18)
            {
                return "Good day.";
            }
            else
            {
                return "Good morning.";
            }
        }
    }
}
