using System.Globalization;
using INDModule.Core.Conflicts;
using INDModule.Core.Elements;
using INDModule.Core.Search;

namespace INDModule.Presentation.ViewModels;

/// <summary>
///     Represents a row of the element table.
/// </summary>
public sealed class ElementRowViewModel : ObservableObject
{
    private const string NoLevelTitle = "(без уровня)";

    private string _newValue = string.Empty;
    private NumberingConflict? _conflict;
    private bool _isInScope;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ElementRowViewModel" /> class.
    /// </summary>
    public ElementRowViewModel(ElementSnapshot snapshot)
    {
        Snapshot = snapshot;
        IdText = snapshot.Id.ToString(CultureInfo.InvariantCulture);
        LevelName = snapshot.Level?.Name ?? NoLevelTitle;
    }

    /// <summary>
    ///     Gets the element data the row was created from.
    /// </summary>
    public ElementSnapshot Snapshot { get; }

    /// <summary>
    ///     Gets the element identifier.
    /// </summary>
    public long Id => Snapshot.Id;

    /// <summary>
    ///     Gets the element identifier as text, cached for the search.
    /// </summary>
    public string IdText { get; }

    /// <summary>
    ///     Gets the element name.
    /// </summary>
    public string Name => Snapshot.Name;

    /// <summary>
    ///     Gets the level name.
    /// </summary>
    public string LevelName { get; }

    /// <summary>
    ///     Gets the current value of the numbered parameter.
    /// </summary>
    public string CurrentValue => Snapshot.CurrentValue;

    /// <summary>
    ///     Gets the new value, or an empty string when the element is outside the scope.
    /// </summary>
    public string NewValue
    {
        get => _newValue;
        private set => SetProperty(ref _newValue, value);
    }

    /// <summary>
    ///     Gets a value indicating whether the element is numbered.
    /// </summary>
    public bool IsInScope
    {
        get => _isInScope;
        private set => SetProperty(ref _isInScope, value);
    }

    /// <summary>
    ///     Gets a value indicating whether the new value duplicates the number of another element.
    /// </summary>
    public bool HasConflict => _conflict is not null;

    /// <summary>
    ///     Gets the explanation of the conflict, or <see langword="null" /> when there is no conflict.
    /// </summary>
    public string? ConflictDescription => _conflict?.Description;

    /// <summary>
    ///     Gets a value indicating whether applying changes the value of the element.
    /// </summary>
    public bool WillChange => IsInScope && !string.Equals(NewValue, CurrentValue, StringComparison.Ordinal);

    /// <summary>
    ///     Gets the short state of the row shown in the table.
    /// </summary>
    public string State => HasConflict ? "Конфликт" : WillChange ? "Изменится" : IsInScope ? "Без изменений" : string.Empty;

    /// <summary>
    ///     Returns whether the row contains the search text. The new value is not searched: in the scope
    ///     «visible in the table» it depends on the search result itself.
    /// </summary>
    public bool Matches(SearchQuery query)
    {
        return query.Matches(IdText) || query.Matches(Name) || query.Matches(LevelName) || query.Matches(CurrentValue);
    }

    internal void Update(string? newValue, NumberingConflict? conflict)
    {
        var hadConflict = HasConflict;
        var oldState = State;
        var oldDescription = ConflictDescription;
        var wasChanging = WillChange;

        IsInScope = newValue is not null;
        NewValue = newValue ?? string.Empty;
        _conflict = conflict;

        if (hadConflict != HasConflict) OnPropertyChanged(nameof(HasConflict));
        if (oldDescription != ConflictDescription) OnPropertyChanged(nameof(ConflictDescription));
        if (wasChanging != WillChange) OnPropertyChanged(nameof(WillChange));
        if (oldState != State) OnPropertyChanged(nameof(State));
    }
}
