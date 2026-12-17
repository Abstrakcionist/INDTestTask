using INDModule.Core.Ordering;
using INDModule.Core.Writing;

namespace INDModule.Core.Settings.Json;

/// <summary>
///     Converts the settings to the file layout and back, replacing invalid values with the defaults.
/// </summary>
internal static class SettingsDocumentMapper
{
    public static SettingsDocument ToDocument(NumberingSettings settings)
    {
        return new SettingsDocument
        {
            LastCategory = settings.LastCategoryKey,
            Scope = settings.Scope.ToString(),
            ConflictPolicy = settings.ConflictPolicy.ToString(),
            Categories = settings.Categories
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => new CategorySettingsDocument
                {
                    Key = pair.Key,
                    Template = pair.Value.Template,
                    StartNumber = pair.Value.StartNumber,
                    Ordering = pair.Value.Ordering.ToString(),
                    ToleranceMm = pair.Value.ToleranceMm
                })
                .ToList()
        };
    }

    public static NumberingSettings FromDocument(SettingsDocument document)
    {
        var settings = new NumberingSettings
        {
            LastCategoryKey = document.LastCategory,
            Scope = ParseEnum(document.Scope, ScopeMode.VisibleInTable),
            ConflictPolicy = ParseEnum(document.ConflictPolicy, ConflictPolicyKind.SkipConflicting)
        };

        foreach (var category in document.Categories ?? [])
        {
            if (string.IsNullOrWhiteSpace(category.Key) || string.IsNullOrWhiteSpace(category.Template)) continue;

            settings.SetCategory(category.Key!, new CategoryNumberingSettings(
                category.Template!,
                category.StartNumber is >= 0 ? category.StartNumber.Value : CategoryNumberingSettings.DefaultStartNumber,
                ParseEnum(category.Ordering, OrderingKind.RowsTopToBottom),
                IsValidTolerance(category.ToleranceMm) ? category.ToleranceMm!.Value : CategoryNumberingSettings.DefaultToleranceMm));
        }

        return settings;
    }

    private static bool IsValidTolerance(double? tolerance)
    {
        return tolerance is { } value && !double.IsNaN(value) && value is >= 0 and <= CategoryNumberingSettings.MaximumToleranceMm;
    }

    private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback) where TEnum : struct, Enum
    {
        return Enum.TryParse<TEnum>(value, true, out var parsed) && Enum.IsDefined(typeof(TEnum), parsed) ? parsed : fallback;
    }
}
