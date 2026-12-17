using INDModule.Core.Conflicts;
using INDModule.Core.Numbering;

namespace INDModule.Core.Tests.Conflicts;

public sealed class ConflictDetectorTests
{
    private readonly ConflictDetector _detector = new();

    [Test]
    public async Task Detect_NumberOfElementOutsideScope_IsConflict()
    {
        NumberAssignment[] assignments = [new(1, "Д-001"), new(2, "Д-002")];
        ElementValue[] current = [new(1, ""), new(2, ""), new(3, "Д-002")];

        var conflicts = _detector.Detect(assignments, current);

        await Assert.That(conflicts.Count).IsEqualTo(1);
        await Assert.That(conflicts[2].Kind).IsEqualTo(ConflictKind.OutOfScopeDuplicate);
        await Assert.That(conflicts[2].ConflictingElementIds.Single()).IsEqualTo(3);
    }

    [Test]
    public async Task Detect_CurrentNumberOfElementInScope_IsNotConflict()
    {
        NumberAssignment[] assignments = [new(1, "Д-002"), new(2, "Д-001")];
        ElementValue[] current = [new(1, "Д-001"), new(2, "Д-002")];

        var conflicts = _detector.Detect(assignments, current);

        await Assert.That(conflicts.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Detect_SameNewNumberInsideScope_IsConflictForEachElement()
    {
        NumberAssignment[] assignments = [new(1, "Д-001"), new(2, "Д-001"), new(3, "Д-002")];
        ElementValue[] current = [new(1, ""), new(2, ""), new(3, "")];

        var conflicts = _detector.Detect(assignments, current);

        await Assert.That(conflicts.Count).IsEqualTo(2);
        await Assert.That(conflicts[1].Kind).IsEqualTo(ConflictKind.InScopeDuplicate);
        await Assert.That(conflicts[1].ConflictingElementIds.Single()).IsEqualTo(2);
    }

    [Test]
    public async Task Detect_NumbersDifferingInCase_AreConflict()
    {
        NumberAssignment[] assignments = [new(1, "d-001")];
        ElementValue[] current = [new(1, ""), new(2, "D-001")];

        var conflicts = _detector.Detect(assignments, current);

        await Assert.That(conflicts.ContainsKey(1)).IsTrue();
    }

    [Test]
    public async Task Detect_EmptyValues_AreNeverConflicts()
    {
        NumberAssignment[] assignments = [new(1, ""), new(2, "")];
        ElementValue[] current = [new(1, ""), new(2, ""), new(3, "")];

        var conflicts = _detector.Detect(assignments, current);

        await Assert.That(conflicts.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Detect_ConflictOutsideAndInside_ReportsOutsideConflict()
    {
        NumberAssignment[] assignments = [new(1, "A"), new(2, "A")];
        ElementValue[] current = [new(1, ""), new(2, ""), new(3, "A")];

        var conflicts = _detector.Detect(assignments, current);

        await Assert.That(conflicts[1].Kind).IsEqualTo(ConflictKind.OutOfScopeDuplicate);
    }

    [Test]
    public async Task Description_ListsAtMostThreeElements()
    {
        var conflict = new NumberingConflict(1, "A", ConflictKind.OutOfScopeDuplicate, [2, 3, 4, 5, 6]);

        await Assert.That(conflict.Description).IsEqualTo("Номер «A» уже есть у элемента вне охвата: 2, 3, 4 и ещё 2");
    }
}
