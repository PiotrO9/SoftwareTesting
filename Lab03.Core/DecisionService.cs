namespace Lab03.Core;

public class DecisionService
{
    // 3.3 · PDF s.
    public string Evaluate(int x, int y)
    {
        int z = x + y;
        string output = "";
        if (z > 100)
            output += "IT IS COMPLETED";

        if (x > 50)
            output += "IT IS NOT COMPLETED";

        return output;
    }
}
