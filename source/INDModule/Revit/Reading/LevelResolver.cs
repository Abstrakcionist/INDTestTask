using INDModule.Core.Elements;

namespace INDModule.Revit.Reading;

/// <summary>
///     Finds the level of elements and caches the levels of one document.
/// </summary>
/// <remarks>
///     <see cref="Element.LevelId" /> is used first. Some elements keep the level only in a parameter
///     (for example, elements hosted on a face), so the reference and base level parameters are checked next.
/// </remarks>
internal sealed class LevelResolver(Document document)
{
    private static readonly BuiltInParameter[] LevelParameters =
    [
        BuiltInParameter.FAMILY_LEVEL_PARAM,
        BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM,
        BuiltInParameter.INSTANCE_SCHEDULE_ONLY_LEVEL_PARAM,
        BuiltInParameter.WALL_BASE_CONSTRAINT
    ];

    private readonly Dictionary<ElementId, LevelInfo?> _levels = new();

    public LevelInfo? Resolve(Element element)
    {
        var levelId = element.LevelId;
        if (levelId == ElementId.InvalidElementId) levelId = FindLevelParameter(element);

        return levelId == ElementId.InvalidElementId ? null : GetLevel(levelId);
    }

    private static ElementId FindLevelParameter(Element element)
    {
        foreach (var parameterId in LevelParameters)
        {
            var parameter = element.get_Parameter(parameterId);
            if (parameter is { StorageType: StorageType.ElementId } && parameter.AsElementId() is var id && id != ElementId.InvalidElementId)
            {
                return id;
            }
        }

        return ElementId.InvalidElementId;
    }

    private LevelInfo? GetLevel(ElementId levelId)
    {
        if (_levels.TryGetValue(levelId, out var cached)) return cached;

        var level = document.GetElement(levelId) is Level revitLevel
            ? new LevelInfo(levelId.ToLongId(), revitLevel.Name, RevitUnits.FeetToMillimeters(revitLevel.Elevation))
            : null;

        _levels[levelId] = level;
        return level;
    }
}
