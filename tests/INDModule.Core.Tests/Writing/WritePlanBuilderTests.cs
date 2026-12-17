using INDModule.Core.Conflicts;
using INDModule.Core.Numbering;
using INDModule.Core.Writing;

namespace INDModule.Core.Tests.Writing;

public sealed class WritePlanBuilderTests
{
    private readonly WritePlanBuilder _builder = new(new ConflictDetector());

    [Test]
    public async Task Build_SplitsWritesUnchangedAndDeleted()
    {
        NumberAssignment[] assignments = [new(1, "Д-001"), new(2, "Д-002"), new(3, "Д-003")];
        var current = new Dictionary<long, string> { [1] = "old", [2] = "Д-002" };

        var plan = _builder.Build(assignments, current, ConflictPolicies.SkipConflicting);

        await Assert.That(plan.Writes.Single().ElementId).IsEqualTo(1);
        await Assert.That(plan.Unchanged.Single()).IsEqualTo(2);
        await Assert.That(plan.Skipped.Single().Reason).IsEqualTo(SkipReason.ElementDeleted);
    }

    [Test]
    public async Task Build_SkipPolicy_SkipsConflictingElements()
    {
        NumberAssignment[] assignments = [new(1, "Д-001"), new(2, "Д-002")];
        var current = new Dictionary<long, string> { [1] = "", [2] = "", [9] = "Д-002" };

        var plan = _builder.Build(assignments, current, ConflictPolicies.SkipConflicting);

        await Assert.That(plan.Writes.Single().ElementId).IsEqualTo(1);
        await Assert.That(plan.Skipped.Single().ElementId).IsEqualTo(2);
        await Assert.That(plan.Skipped.Single().Reason).IsEqualTo(SkipReason.Conflict);
    }

    [Test]
    public async Task Build_WriteAnywayPolicy_WritesConflictingElements()
    {
        NumberAssignment[] assignments = [new(1, "Д-001"), new(2, "Д-002")];
        var current = new Dictionary<long, string> { [1] = "", [2] = "", [9] = "Д-002" };

        var plan = _builder.Build(assignments, current, ConflictPolicies.WriteAnyway);

        await Assert.That(plan.Writes.Count).IsEqualTo(2);
        await Assert.That(plan.Skipped.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Build_ValueChangedOnlyInCase_IsWritten()
    {
        NumberAssignment[] assignments = [new(1, "Д-001")];
        var current = new Dictionary<long, string> { [1] = "д-001" };

        var plan = _builder.Build(assignments, current, ConflictPolicies.SkipConflicting);

        await Assert.That(plan.Writes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task Build_ConflictWithDeletedScopeElement_IsIgnored()
    {
        NumberAssignment[] assignments = [new(1, "A"), new(2, "A")];
        var current = new Dictionary<long, string> { [1] = "" };

        var plan = _builder.Build(assignments, current, ConflictPolicies.SkipConflicting);

        await Assert.That(plan.Writes.Single().ElementId).IsEqualTo(1);
    }
}
