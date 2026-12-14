namespace Lab03.Core;

public class McdcService
{
    // 3.5 · PDF s.
    public bool Evaluate(bool a, bool b, bool c)
    {
        return a && (b || c);
    }
}
