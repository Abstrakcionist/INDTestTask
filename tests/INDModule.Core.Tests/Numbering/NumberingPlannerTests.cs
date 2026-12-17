using INDModule.Core.Elements;
using INDModule.Core.Numbering;
using INDModule.Core.Ordering;
using INDModule.Core.Templates;
using static INDModule.Core.Tests.TestElements;

namespace INDModule.Core.Tests.Numbering;

public sealed class NumberingPlannerTests
{
    private static readonly NumberingOptions Rows = new(OrderingKind.RowsTopToBottom, 500);
    private readonly NumberingPlanner _planner = new(new OrderingStrategyProvider());
    private readonly NumberTemplate _template = new NumberTemplateParser().Parse("{Уровень}-{N:00}").Template!;

    [Test]
    public async Task Plan_RestartsCounterOnEachLevel()
    {
        var elements = new[]
        {
            At(1, 0, 0, Level2),
            At(2, 1000, 0, Level1),
            At(3, 0, 0, Level1),
            At(4, 1000, 0, Level2)
        };

        var values = Render(elements, 1);

        await Assert.That(values).IsEqualTo("3=Этаж 1-01;2=Этаж 1-02;1=Этаж 2-01;4=Этаж 2-02");
    }

    [Test]
    public async Task Plan_OrdersLevelsByElevation()
    {
        var elements = new[]
        {
            At(1, 0, 0, Level2),
            At(2, 0, 0, Basement),
            At(3, 0, 0, Level1)
        };

        var plan = _planner.Plan(elements, Rows);

        await Assert.That(string.Join(",", plan.Slots.Select(slot => slot.ElementId))).IsEqualTo("2,3,1");
    }

    [Test]
    public async Task Plan_UnplacedElements_FollowPlacedOnesWithoutShiftingThem()
    {
        var elements = new[]
        {
            Unplaced(9),
            At(5, 1000, 0),
            Unplaced(2),
            At(7, 0, 0)
        };

        var values = Render(elements, 1);

        await Assert.That(values).IsEqualTo("7=Этаж 1-01;5=Этаж 1-02;2=Этаж 1-03;9=Этаж 1-04");
    }

    [Test]
    public async Task Plan_ElementsWithoutLevel_FormLastGroupWithEmptyLevelName()
    {
        var elements = new[]
        {
            WithoutLevel(1, 0, 0),
            At(2, 0, 0, Level2)
        };

        var values = Render(elements, 1);

        await Assert.That(values).IsEqualTo("2=Этаж 2-01;1=-01");
    }

    [Test]
    public async Task Render_UsesStartNumber()
    {
        var values = Render([At(1, 0, 0), At(2, 1000, 0)], 10);

        await Assert.That(values).IsEqualTo("1=Этаж 1-10;2=Этаж 1-11");
    }

    [Test]
    public async Task Plan_EmptyScope_ReturnsEmptyPlan()
    {
        var plan = _planner.Plan([], Rows);

        await Assert.That(plan.Slots.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Plan_TwoLevelsWithSameName_KeepSeparateCounters()
    {
        var twin = new LevelInfo(999, Level1.Name, 6600);
        var plan = _planner.Plan([At(1, 0, 0, Level1), At(2, 0, 0, twin)], Rows);

        await Assert.That(plan.Slots.All(slot => slot.Ordinal == 0)).IsTrue();
    }

    private string Render(IEnumerable<ElementSnapshot> elements, int startNumber)
    {
        var assignments = _planner.Plan(elements, Rows).Render(_template, startNumber);
        return string.Join(";", assignments.Select(assignment => $"{assignment.ElementId}={assignment.Value}"));
    }
}
