using System.Runtime.Serialization;

namespace INDModule.Core.Settings.Json;

/// <summary>
///     Represents the layout of the settings file.
/// </summary>
/// <remarks>
///     Enumerations are stored by name and every value is optional, so the file stays readable, can be edited
///     by hand and survives renamed or removed options: unknown values fall back to the defaults.
/// </remarks>
[DataContract]
internal sealed class SettingsDocument
{
    public const int CurrentSchemaVersion = 1;

    [DataMember(Name = "schemaVersion", Order = 0)]
    public int SchemaVersion { get; set; } = CurrentSchemaVersion;

    [DataMember(Name = "lastCategory", Order = 1, EmitDefaultValue = false)]
    public string? LastCategory { get; set; }

    [DataMember(Name = "scope", Order = 2, EmitDefaultValue = false)]
    public string? Scope { get; set; }

    [DataMember(Name = "conflictPolicy", Order = 3, EmitDefaultValue = false)]
    public string? ConflictPolicy { get; set; }

    [DataMember(Name = "categories", Order = 4, EmitDefaultValue = false)]
    public List<CategorySettingsDocument>? Categories { get; set; }
}

/// <summary>
///     Represents the layout of the category settings in the settings file.
/// </summary>
[DataContract]
internal sealed class CategorySettingsDocument
{
    [DataMember(Name = "key", Order = 0)]
    public string? Key { get; set; }

    [DataMember(Name = "template", Order = 1, EmitDefaultValue = false)]
    public string? Template { get; set; }

    [DataMember(Name = "startNumber", Order = 2, EmitDefaultValue = false)]
    public int? StartNumber { get; set; }

    [DataMember(Name = "ordering", Order = 3, EmitDefaultValue = false)]
    public string? Ordering { get; set; }

    [DataMember(Name = "toleranceMm", Order = 4, EmitDefaultValue = false)]
    public double? ToleranceMm { get; set; }
}
