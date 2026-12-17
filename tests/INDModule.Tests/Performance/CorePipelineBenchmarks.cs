using System.Diagnostics;
using INDModule.Core.Conflicts;
using INDModule.Core.Elements;
using INDModule.Core.Numbering;
using INDModule.Core.Ordering;
using INDModule.Core.Search;
using INDModule.Core.Templates;
using INDModule.Core.Writing;

namespace INDModule.Tests.Performance;

public sealed class CorePipelineBenchmarks
{
    [Test]
    public async Task TenThousandElements_CorePipeline_CompletesWithinBudget()
    {
        const int count = 10_000;
        var elements = CreateGrid(count);
        var template = new NumberTemplateParser().Parse("Д-{Уровень}-{N:000}").Template!;
        var planner = new NumberingPlanner(new OrderingStrategyProvider());
        var detector = new ConflictDetector();
        var options = new NumberingOptions(OrderingKind.RowsTopToBottom, 1000);

        WarmUp(elements, template, planner, detector, options);

        var orderMs = Measure(() => BandSweepOrderingStrategy.RowsTopToBottom.Order(elements, 1000));
        var planMs = Measure(() =>
        {
            var plan = planner.Plan(elements, options);
            return plan.Render(template, 1);
        });
        var searchMs = Measure(() =>
        {
            var query = SearchQuery.Parse("Этаж 1");
            return elements.Count(element => query.Matches(element.Id.ToString())
                                            || query.Matches($"Элемент {element.Id}")
                                            || query.Matches(element.Level?.Name ?? string.Empty)
                                            || query.Matches(element.CurrentValue));
        });
        var conflictMs = Measure(() =>
        {
            var plan = planner.Plan(elements, options).Render(template, 1);
            var outside = new[] { new ElementValue(9_999_999, "Д-Этаж 1-001") };
            return detector.Detect(plan, outside);
        });
        var writePlanMs = Measure(() =>
        {
            var plan = planner.Plan(elements, options).Render(template, 1);
            var current = elements.ToDictionary(element => element.Id, element => element.CurrentValue);
            return new WritePlanBuilder(detector).Build(plan, current, ConflictPolicies.SkipConflicting);
        });

        var report = string.Join(Environment.NewLine,
        [
            $"[perf] N={count}",
            $"[perf] order={orderMs:F1} ms",
            $"[perf] plan+render={planMs:F1} ms",
            $"[perf] search={searchMs:F1} ms",
            $"[perf] conflicts={conflictMs:F1} ms",
            $"[perf] write-plan={writePlanMs:F1} ms"
        ]);
        await TestContext.Current!.OutputWriter.WriteLineAsync(report);

        await Assert.That(orderMs).IsLessThan(500);
        await Assert.That(planMs).IsLessThan(1000);
        await Assert.That(searchMs).IsLessThan(500);
        await Assert.That(conflictMs).IsLessThan(1500);
        await Assert.That(writePlanMs).IsLessThan(1500);
    }

    private static List<ElementSnapshot> CreateGrid(int count)
    {
        var levels = new[] { TestElements.Basement, TestElements.Level1, TestElements.Level2 };
        var elements = new List<ElementSnapshot>(count);
        for (var i = 0; i < count; i++)
        {
            var level = levels[i % levels.Length];
            var row = i / 100;
            var column = i % 100;
            elements.Add(TestElements.At(i + 1, column * 1200, -row * 1200, level, i % 17 == 0 ? $"old-{i}" : string.Empty));
        }

        return elements;
    }

    private static void WarmUp(
        IReadOnlyList<ElementSnapshot> elements,
        NumberTemplate template,
        INumberingPlanner planner,
        IConflictDetector detector,
        NumberingOptions options)
    {
        _ = BandSweepOrderingStrategy.RowsTopToBottom.Order(elements.Take(200), 1000);
        var sample = elements.Take(200).ToList();
        var plan = planner.Plan(sample, options).Render(template, 1);
        _ = detector.Detect(plan, []);
        _ = SearchQuery.Parse("Этаж").Matches("Этаж 1");
        _ = new WritePlanBuilder(detector).Build(plan, sample.ToDictionary(element => element.Id, element => element.CurrentValue),
            ConflictPolicies.SkipConflicting);
    }

    private static double Measure(Action action)
    {
        // JIT and GC can distort a single sample; take the median of several runs.
        var samples = new double[5];
        for (var i = 0; i < samples.Length; i++)
        {
            var watch = Stopwatch.StartNew();
            action();
            watch.Stop();
            samples[i] = watch.Elapsed.TotalMilliseconds;
        }

        Array.Sort(samples);
        return samples[samples.Length / 2];
    }

    private static double Measure<T>(Func<T> action)
    {
        return Measure(() => { _ = action(); });
    }
}
