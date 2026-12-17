using INDModule.Core.Conflicts;
using INDModule.Core.Numbering;
using INDModule.Core.Ordering;
using INDModule.Core.Templates;

namespace INDModule.Presentation.Services;

/// <summary>
///     Groups the domain services that compute the numbering preview.
/// </summary>
/// <param name="TemplateParser">Parses the number template.</param>
/// <param name="Planner">Orders the elements of the scope.</param>
/// <param name="ConflictDetector">Finds duplicate numbers.</param>
public sealed record NumberingServices(INumberTemplateParser TemplateParser, INumberingPlanner Planner, IConflictDetector ConflictDetector)
{
    /// <summary>
    ///     Creates the services with the built-in implementations.
    /// </summary>
    public static NumberingServices CreateDefault()
    {
        return new NumberingServices(
            new NumberTemplateParser(),
            new NumberingPlanner(new OrderingStrategyProvider()),
            new ConflictDetector());
    }
}
