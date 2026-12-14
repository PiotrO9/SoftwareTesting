namespace Lab03.Core;

public class LoopService
{
    // 3.6 · PDF s.
    public (int Outer, int Inner) CountIterations(int outerLimit = 200, int innerLimit = 300)
    {
        int outer = 0;
        int inner = 0;
        for (int i = 1; i <= outerLimit; i++)
        {
            outer++;
            for (int j = 1; j <= innerLimit; j++)
            {
                inner++;
            }
        }

        return (outer, inner);
    }
}
