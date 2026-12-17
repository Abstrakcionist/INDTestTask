using INDModule.Core.Elements;
using INDModule.Core.Writing;

namespace INDModule.Core.Settings;

/// <summary>
///     Represents the numbering settings kept between Revit sessions.
/// </summary>
/// <remarks>
///     Only user preferences are stored. Search text and the model selection belong to a particular document
///     and moment, so restoring them in another session would be confusing.
/// </remarks>
public sealed class NumberingSettings
{
    private readonly Dictionary<string, CategoryNumberingSettings> _categories = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    ///     Gets or sets the key of the category selected last.
    /// </summary>
    public string? LastCategoryKey { get; set; }

    /// <summary>
    ///     Gets or sets the numbering scope.
    /// </summary>
    public ScopeMode Scope { get; set; } = ScopeMode.VisibleInTable;

    /// <summary>
    ///     Gets or sets the policy for conflicting numbers.
    /// </summary>
    public ConflictPolicyKind ConflictPolicy { get; set; } = ConflictPolicyKind.SkipConflicting;

    /// <summary>
    ///     Gets the settings of the categories the user has changed, keyed by category key.
    /// </summary>
    public IReadOnlyDictionary<string, CategoryNumberingSettings> Categories => _categories;

    /// <summary>
    ///     Gets the settings of the category, or the defaults when the user has not changed them yet.
    /// </summary>
    public CategoryNumberingSettings GetCategory(CategoryDescriptor category)
    {
        return _categories.TryGetValue(category.Key, out var settings)
            ? settings
            : CategoryNumberingSettings.CreateDefault(category.DefaultTemplate);
    }

    /// <summary>
    ///     Stores the settings of the category.
    /// </summary>
    public void SetCategory(string categoryKey, CategoryNumberingSettings settings)
    {
        _categories[categoryKey] = settings;
    }
}
