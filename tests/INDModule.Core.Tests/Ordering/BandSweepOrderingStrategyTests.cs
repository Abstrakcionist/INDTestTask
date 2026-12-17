using INDModule.Core.Ordering;
using static INDModule.Core.Tests.TestElements;

namespace INDModule.Core.Tests.Ordering;

public sealed class BandSweepOrderingStrategyTests
{
    [Test]
    public async Task Rows_OrdersTopToBottomThenLeftToRight()
    {
        var elements = new[]
        {
            At(1, 5000, 0),
            At(2, 0, 0),
            At(3, 5000, 4000),
            At(4, 0, 4000)
        };

        var ordered = BandSweepOrderingStrategy.RowsTopToBottom.Order(elements, 500);

        await Assert.That(Ids(ordered)).IsEqualTo("4,3,2,1");
    }

    [Test]
    public async Task Rows_ElementsWithinTolerance_FormOneRow()
    {
        var elements = new[]
        {
            At(1, 3000, 1000),
            At(2, 0, 1300),
            At(3, 6000, 900)
        };

        var ordered = BandSweepOrderingStrategy.RowsTopToBottom.Order(elements, 500);

        await Assert.That(Ids(ordered)).IsEqualTo("2,1,3");
    }

    [Test]
    public async Task Rows_SlopedLine_DoesNotMergeRowsBeyondTolerance()
    {
        // Each element is 300 mm lower than the previous one: chaining would merge them all into one row,
        // comparing with the first element of the row splits them every 500 mm.
        var elements = new[]
        {
            At(1, 3000, 3000),
            At(2, 2000, 2700),
            At(3, 1000, 2400),
            At(4, 0, 2100)
        };

        var ordered = BandSweepOrderingStrategy.RowsTopToBottom.Order(elements, 500);

        await Assert.That(Ids(ordered)).IsEqualTo("2,1,4,3");
    }

    [Test]
    public async Task Rows_ZeroTolerance_PutsEveryDistinctHeightInOwnRow()
    {
        var elements = new[]
        {
            At(1, 1000, 10),
            At(2, 0, 0)
        };

        var ordered = BandSweepOrderingStrategy.RowsTopToBottom.Order(elements, 0);

        await Assert.That(Ids(ordered)).IsEqualTo("1,2");
    }

    [Test]
    public async Task Rows_SamePosition_IsOrderedByIdentifier()
    {
        var elements = new[]
        {
            At(7, 0, 0),
            At(3, 0, 0),
            At(5, 0, 0)
        };

        var ordered = BandSweepOrderingStrategy.RowsTopToBottom.Order(elements, 100);

        await Assert.That(Ids(ordered)).IsEqualTo("3,5,7");
    }

    [Test]
    public async Task Columns_OrdersLeftToRightThenTopToBottom()
    {
        var elements = new[]
        {
            At(1, 5000, 0),
            At(2, 0, 0),
            At(3, 5000, 4000),
            At(4, 0, 4000)
        };

        var ordered = BandSweepOrderingStrategy.ColumnsLeftToRight.Order(elements, 500);

        await Assert.That(Ids(ordered)).IsEqualTo("4,2,3,1");
    }

    [Test]
    public async Task Order_ElementWithoutPosition_Throws()
    {
        await Assert.That(() => BandSweepOrderingStrategy.RowsTopToBottom.Order([Unplaced(1)], 100)).Throws<ArgumentException>();
    }

    private static string Ids(IEnumerable<INDModule.Core.Elements.ElementSnapshot> elements)
    {
        return string.Join(",", elements.Select(element => element.Id));
    }
}
