namespace Lab03.Core;

public class ConditionService
{
    // 3.4 · PDF s.
    public string CheckFirst(int num1, int num2)
    {
        if (num1 > 0 && num1 + num2 < 15)
            return "valid input";
        else
            return "invalid input";
    }

    // 3.4 · PDF s.
    public string CheckSecond(int num1, int num2)
    {
        if ((num1 > 0 || num2 < 10) && num1 + num2 < 15)
            return "valid input";
        else
            return "invalid input";
    }
}
