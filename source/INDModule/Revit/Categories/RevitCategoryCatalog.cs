using INDModule.Core.Elements;
using INDModule.Core.Model;

namespace INDModule.Revit.Categories;

/// <summary>
///     Provides the categories available for numbering.
/// </summary>
/// <remarks>To add a category, add one definition to <see cref="Definitions" />; no other code changes.</remarks>
public sealed class RevitCategoryCatalog : ICategoryCatalog
{
    private static readonly IReadOnlyList<RevitCategoryDefinition> Definitions =
    [
        new(new CategoryDescriptor("walls", "Стены", "Марка", "С-{Уровень}-{N:000}"), BuiltInCategory.OST_Walls, BuiltInParameter.ALL_MODEL_MARK),
        new(new CategoryDescriptor("doors", "Двери", "Марка", "Д-{Уровень}-{N:000}"), BuiltInCategory.OST_Doors, BuiltInParameter.ALL_MODEL_MARK),
        new(new CategoryDescriptor("windows", "Окна", "Марка", "О-{Уровень}-{N:000}"), BuiltInCategory.OST_Windows, BuiltInParameter.ALL_MODEL_MARK),
        new(new CategoryDescriptor("rooms", "Помещения", "Номер", "{Уровень}.{N:00}"), BuiltInCategory.OST_Rooms, BuiltInParameter.ROOM_NUMBER,
            BuiltInParameter.ROOM_NAME)
    ];

    private readonly Dictionary<string, RevitCategoryDefinition> _definitionsByKey =
        Definitions.ToDictionary(definition => definition.Descriptor.Key, StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public IReadOnlyList<CategoryDescriptor> Categories { get; } = Definitions.Select(definition => definition.Descriptor).ToList();

    /// <summary>
    ///     Gets the definition of the category.
    /// </summary>
    /// <exception cref="NumberingException">The category is unknown.</exception>
    public RevitCategoryDefinition Get(string categoryKey)
    {
        return _definitionsByKey.TryGetValue(categoryKey, out var definition)
            ? definition
            : throw new NumberingException($"Категория «{categoryKey}» не поддерживается.");
    }
}
