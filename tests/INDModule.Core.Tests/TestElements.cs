using INDModule.Core.Elements;

namespace INDModule.Core.Tests;

internal static class TestElements
{
    public static readonly LevelInfo Level1 = new(100, "Этаж 1", 0);
    public static readonly LevelInfo Level2 = new(200, "Этаж 2", 3300);
    public static readonly LevelInfo Basement = new(300, "Подвал", -3000);

    public static ElementSnapshot At(long id, double x, double y, LevelInfo? level = null, string currentValue = "")
    {
        return new ElementSnapshot(id, $"Элемент {id}", level ?? Level1, new PlanPoint(x, y), currentValue);
    }

    public static ElementSnapshot Unplaced(long id, LevelInfo? level = null, string currentValue = "")
    {
        return new ElementSnapshot(id, $"Элемент {id}", level ?? Level1, null, currentValue);
    }

    public static ElementSnapshot WithoutLevel(long id, double x, double y, string currentValue = "")
    {
        return new ElementSnapshot(id, $"Элемент {id}", null, new PlanPoint(x, y), currentValue);
    }
}
