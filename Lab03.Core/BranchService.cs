namespace Lab03.Core;

public class BranchService
{
    // 3.2 · PDF s.
    public string Evaluate(int a, int b)
    {
        string output = "";
        if (a + b > 10)
            output += "A+B is Large";

        if (a > 5)
            output += "A is Large";

        return output;
    }
}
