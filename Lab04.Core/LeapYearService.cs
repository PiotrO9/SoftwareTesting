namespace Lab04.Core;

public class LeapYearService
{
    // 4.1 · Oryginał z Lab 4. Zachowaj go do porównania.
    public bool IsLeapYear(int year)
    {
        bool isLeapYear = false;
        if (year % 400 == 0 && year % 100 == 0)
        {
            isLeapYear = true;
        }
        else if (year % 4 == 0 && year % 100 != 0)
        {
            isLeapYear = true;
        }
        else
        {
            isLeapYear = false;
        }

        return isLeapYear;
    }

    // M1 · TODO: wprowadź jedną mutację instrukcji w tej kopii.
    public bool IsLeapYearM1(int year)
    {
        bool isLeapYear = false;
        if (year % 400 == 0 && year % 100 == 0)
        {
            //isLeapYear = true;
        }
        else if (year % 4 == 0 && year % 100 != 0)
        {
            isLeapYear = true;
        }
        else
        {
            isLeapYear = false;
        }

        return isLeapYear;
    }

    // M2 · TODO: wprowadź jedną mutację instrukcji w tej kopii.
    public bool IsLeapYearM2(int year)
    {
        bool isLeapYear = false;
        if (year % 400 == 0 && year % 100 == 0)
        {
            isLeapYear = true;
        }
        else if (year % 4 == 0 && year % 100 != 0)
        {
            //isLeapYear = true;
        }
        else
        {
            isLeapYear = false;
        }

        return isLeapYear;
    }

    // M3 · TODO: wprowadź jedną mutację instrukcji w tej kopii.
    public bool IsLeapYearM3(int year)
    {
        bool isLeapYear = false;
        if (year % 400 == 0 && year % 100 == 0)
        {
            isLeapYear = true;
        }
        else if (year % 4 == 0 && year % 100 != 0)
        {
            isLeapYear = true;
        }
        else
        {
            //isLeapYear = false;
        }

        return isLeapYear;
    }
}
