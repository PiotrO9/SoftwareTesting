namespace Lab03.Core;

public class SizeService
{
    // 3.1 · PDF s.
    public string GetSize(int number)
    {
        switch (number)
        {
            case 29:
                return "Small";
            case 42:
                return "Medium";
            case 44:
                return "Large";
            case 48:
                return "Extra Large";
            default:
                return "Unknown";
        }
    }
}
