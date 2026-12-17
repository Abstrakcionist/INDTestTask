using INDModule.Core.Elements;
using INDModule.Revit.Categories;

namespace INDModule.Revit.Reading;

/// <summary>
///     Reads the elements of a category from a document.
/// </summary>
/// <remarks>Must be called in the Revit API context.</remarks>
public sealed class ElementSnapshotReader
{
    /// <summary>
    ///     Reads the data required for the table and the numbering order.
    /// </summary>
    public IReadOnlyList<ElementSnapshot> Read(Document document, RevitCategoryDefinition category)
    {
        var levels = new LevelResolver(document);
        var snapshots = new List<ElementSnapshot>();

        foreach (var element in Collect(document, category))
        {
            snapshots.Add(new ElementSnapshot(
                element.Id.ToLongId(),
                ReadName(element, category),
                levels.Resolve(element),
                PositionResolver.Resolve(element),
                ReadNumber(element, category)));
        }

        return snapshots;
    }

    /// <summary>
    ///     Reads only the current numbers, which is enough to check conflicts right before writing.
    /// </summary>
    public IReadOnlyDictionary<long, string> ReadNumbers(Document document, RevitCategoryDefinition category)
    {
        var numbers = new Dictionary<long, string>();
        foreach (var element in Collect(document, category))
        {
            numbers[element.Id.ToLongId()] = ReadNumber(element, category);
        }

        return numbers;
    }

    private static FilteredElementCollector Collect(Document document, RevitCategoryDefinition category)
    {
        return new FilteredElementCollector(document)
            .OfCategory(category.Category)
            .WhereElementIsNotElementType();
    }

    private static string ReadNumber(Element element, RevitCategoryDefinition category)
    {
        return element.get_Parameter(category.NumberParameter)?.AsString() ?? string.Empty;
    }

    private static string ReadName(Element element, RevitCategoryDefinition category)
    {
        if (category.NameParameter is { } nameParameter)
        {
            return element.get_Parameter(nameParameter)?.AsString() ?? string.Empty;
        }

        return element is FamilyInstance { Symbol: { } symbol }
            ? $"{symbol.FamilyName}: {symbol.Name}"
            : element.Name;
    }
}
