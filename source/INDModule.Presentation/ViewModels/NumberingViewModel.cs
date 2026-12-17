using System.Diagnostics;
using System.Globalization;
using INDModule.Core.Conflicts;
using INDModule.Core.Diagnostics;
using INDModule.Core.Elements;
using INDModule.Core.Model;
using INDModule.Core.Numbering;
using INDModule.Core.Ordering;
using INDModule.Core.Search;
using INDModule.Core.Settings;
using INDModule.Core.Templates;
using INDModule.Core.Writing;
using INDModule.Presentation.Services;

namespace INDModule.Presentation.ViewModels;

/// <summary>
///     Represents the state and commands of the numbering window.
/// </summary>
/// <remarks>
///     <para>
///         All members are used on the UI thread. The model is accessed only through <see cref="IModelGateway" />,
///         whose tasks complete on the UI thread as well, so the state needs no locking.
///     </para>
///     <para>
///         The numbering order is cached: it is rebuilt only when the scope, the order or the tolerance changes.
///         Editing the template or the start number only renders the cached order again.
///     </para>
/// </remarks>
public sealed partial class NumberingViewModel : ObservableObject, IDisposable
{
    private const string UnexpectedErrorMessage = "Произошла непредвиденная ошибка. Подробности записаны в журнал.";

    private static readonly IReadOnlyList<OptionItem<OrderingKind>> OrderingChoices =
    [
        new(OrderingKind.RowsTopToBottom, "Рядами: сверху вниз, слева направо"),
        new(OrderingKind.ColumnsLeftToRight, "Колонками: слева направо, сверху вниз")
    ];

    private static readonly IReadOnlyList<OptionItem<ConflictPolicyKind>> ConflictPolicyChoices =
    [
        new(ConflictPolicyKind.SkipConflicting, "Пропустить конфликтующие элементы"),
        new(ConflictPolicyKind.WriteAnyway, "Записать, оставив дубликаты")
    ];

    private readonly IModelGateway _gateway;
    private readonly IActiveDocumentMonitor _monitor;
    private readonly ISettingsStore _settingsStore;
    private readonly NumberingServices _services;
    private readonly IUiDispatcher _dispatcher;
    private readonly IDialogService _dialogs;
    private readonly IAppLogger _logger;

    private NumberingSettings _settings = new();
    private IReadOnlyList<ElementRowViewModel> _allRows = [];
    private Dictionary<long, ElementRowViewModel> _rowsById = new();
    private HashSet<long> _selectedIds = [];
    private TemplateParseResult _template;
    private NumberingPlan _plan = NumberingPlan.Empty;
    private bool _isPlanDirty = true;
    private IReadOnlyList<NumberAssignment> _assignments = [];
    private int _loadVersion;
    private int _busyCount;
    private bool _isApplyingSettings;
    private bool _isInitialized;
    private bool _isDisposed;

    [ObservableProperty] private CategoryDescriptor? _selectedCategory;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DocumentTitle))]
    [NotifyCanExecuteChangedFor(nameof(ApplyCommand), nameof(RefreshSelectionCommand))]
    private DocumentInfo? _document;

    [ObservableProperty] private string? _documentWarning;
    [ObservableProperty] private bool _isModelChanged;
    [ObservableProperty] private IReadOnlyList<ElementRowViewModel> _visibleRows = [];
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private string _templateText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasTemplateError))]
    private string? _templateError;

    [ObservableProperty] private string? _templateWarning;
    [ObservableProperty] private string _startNumberText = "1";
    [ObservableProperty] private string _toleranceText = "1000";
    [ObservableProperty] private string? _inputError;
    [ObservableProperty] private OptionItem<OrderingKind> _selectedOrdering = OrderingChoices[0];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsVisibleScope), nameof(IsSelectionScope))]
    private ScopeMode _scope;

    [ObservableProperty] private OptionItem<ConflictPolicyKind> _selectedConflictPolicy = ConflictPolicyChoices[0];
    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private int _scopeCount;
    [ObservableProperty] private int _changeCount;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasConflicts))]
    private int _conflictCount;
    [ObservableProperty] private int _selectedInModelCount;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ApplyCommand), nameof(ReloadCommand), nameof(RefreshSelectionCommand))]
    private bool _isBusy;

    [ObservableProperty] private string _statusText = string.Empty;
    [ObservableProperty] private bool _isProgressIndeterminate = true;
    [ObservableProperty] private double _progressValue;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberingViewModel" /> class.
    /// </summary>
    public NumberingViewModel(
        IModelGateway gateway,
        IActiveDocumentMonitor monitor,
        ICategoryCatalog catalog,
        ISettingsStore settingsStore,
        NumberingServices services,
        IUiDispatcher dispatcher,
        IDialogService dialogs,
        IAppLogger logger)
    {
        _gateway = gateway;
        _monitor = monitor;
        _settingsStore = settingsStore;
        _services = services;
        _dispatcher = dispatcher;
        _dialogs = dialogs;
        _logger = logger;
        _template = services.TemplateParser.Parse(string.Empty);
        Categories = catalog.Categories;
    }

    /// <summary>
    ///     Gets the categories available for numbering.
    /// </summary>
    public IReadOnlyList<CategoryDescriptor> Categories { get; }

    /// <summary>
    ///     Gets the available numbering orders.
    /// </summary>
    public IReadOnlyList<OptionItem<OrderingKind>> OrderingOptions => OrderingChoices;

    /// <summary>
    ///     Gets the available conflict policies.
    /// </summary>
    public IReadOnlyList<OptionItem<ConflictPolicyKind>> ConflictPolicyOptions => ConflictPolicyChoices;

    /// <summary>
    ///     Gets the title of the active document.
    /// </summary>
    public string DocumentTitle => Document?.Title ?? "Нет открытого проекта";

    /// <summary>
    ///     Gets a value indicating whether the template has errors.
    /// </summary>
    public bool HasTemplateError => TemplateError is not null;

    /// <summary>
    ///     Gets a value indicating whether some new numbers conflict with other elements.
    /// </summary>
    public bool HasConflicts => ConflictCount > 0;

    /// <summary>
    ///     Gets or sets a value indicating whether the elements visible in the table are numbered.
    /// </summary>
    public bool IsVisibleScope
    {
        get => Scope == ScopeMode.VisibleInTable;
        set
        {
            if (value) Scope = ScopeMode.VisibleInTable;
        }
    }

    /// <summary>
    ///     Gets or sets a value indicating whether the elements selected in the model are numbered.
    /// </summary>
    public bool IsSelectionScope
    {
        get => Scope == ScopeMode.SelectedInModel;
        set
        {
            if (value) Scope = ScopeMode.SelectedInModel;
        }
    }

    /// <summary>
    ///     Restores the settings, subscribes to document changes and loads the elements of the active document.
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_isInitialized) return;
        _isInitialized = true;

        _settings = _settingsStore.Load();
        _isApplyingSettings = true;
        try
        {
            Scope = _settings.Scope;
            SelectedConflictPolicy = ConflictPolicyChoices.FirstOrDefault(option => option.Value == _settings.ConflictPolicy) ?? ConflictPolicyChoices[0];
            SelectedCategory = Categories.FirstOrDefault(category =>
                string.Equals(category.Key, _settings.LastCategoryKey, StringComparison.OrdinalIgnoreCase)) ?? Categories.FirstOrDefault();
            if (SelectedCategory is not null) LoadCategorySettings(SelectedCategory);
        }
        finally
        {
            _isApplyingSettings = false;
        }

        _monitor.ActiveDocumentChanged += OnActiveDocumentChanged;
        _monitor.DocumentModified += OnDocumentModified;

        Recalculate();
        await LoadAsync();
        if (Scope == ScopeMode.SelectedInModel) await RefreshSelectionAsync();
    }

    /// <summary>
    ///     Saves the current settings. Failures are logged and do not interrupt the user.
    /// </summary>
    public void SaveSettings()
    {
        if (!_isInitialized) return;

        if (SelectedCategory is not null) StoreCategorySettings(SelectedCategory);
        _settings.LastCategoryKey = SelectedCategory?.Key;
        _settings.Scope = Scope;
        _settings.ConflictPolicy = SelectedConflictPolicy.Value;

        try
        {
            _settingsStore.Save(_settings);
        }
        catch (Exception exception)
        {
            _logger.Warning("Cannot save the numbering settings.", exception);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed) return;

        _isDisposed = true;
        _loadVersion++;
        _monitor.ActiveDocumentChanged -= OnActiveDocumentChanged;
        _monitor.DocumentModified -= OnDocumentModified;
    }

    [RelayCommand(CanExecute = nameof(CanReload))]
    private Task ReloadAsync() => LoadAsync();

    private bool CanReload() => !IsBusy && SelectedCategory is not null;

    [RelayCommand(CanExecute = nameof(CanRefreshSelection))]
    private async Task RefreshSelectionAsync()
    {
        var document = Document;
        if (document is null) return;

        using var busy = BeginBusy("Чтение выбора в модели…");
        try
        {
            var selectedIds = await _gateway.GetSelectedElementIdsAsync(document.Token);
            if (_isDisposed || document.Token != Document?.Token) return;

            _selectedIds = new HashSet<long>(selectedIds);
            UpdateSelectionCount();
            StatusText = $"Выбрано в модели элементов категории: {SelectedInModelCount:N0}";
            if (Scope == ScopeMode.SelectedInModel) InvalidatePlan();
        }
        catch (NumberingException exception)
        {
            StatusText = exception.Message;
        }
        catch (Exception exception)
        {
            _logger.Error("Cannot read the selection.", exception);
            _dialogs.ShowError("Не удалось прочитать выбор в модели. Подробности записаны в журнал.");
        }
    }

    private bool CanRefreshSelection() => !IsBusy && Document is not null;

    [RelayCommand(CanExecute = nameof(CanApply))]
    private async Task ApplyAsync()
    {
        var document = Document!;
        var category = SelectedCategory!;
        var policy = SelectedConflictPolicy.Value;

        if (ConflictCount > 0 && policy == ConflictPolicyKind.WriteAnyway &&
            !_dialogs.Confirm($"Номера {ConflictCount:N0} элементов совпадут с номерами других элементов. Записать, оставив дубликаты?"))
        {
            return;
        }

        var request = new ApplyRequest(document.Token, category.Key, _assignments, policy);
        var rowsBeforeApply = _rowsById;
        ApplyReport report;

        using (BeginBusy($"Запись номеров: {ChangeCount:N0}…", true))
        {
            try
            {
                report = await _gateway.ApplyAsync(request, new Progress<double>(value => ProgressValue = value));
            }
            catch (NumberingException exception)
            {
                _logger.Warning($"Apply was refused: {exception.Message}", exception);
                _dialogs.ShowError(exception.Message);
                await LoadAsync();
                return;
            }
            catch (Exception exception)
            {
                _logger.Error("Cannot apply the numbers.", exception);
                _dialogs.ShowError("Не удалось записать номера, модель не изменена. Подробности записаны в журнал.");
                return;
            }
        }

        _logger.Info($"Applied '{category.Key}' in '{document.Title}': updated {report.Updated}, unchanged {report.Unchanged}, " +
                     $"skipped {report.Skipped.Count}, warnings {report.SuppressedWarnings}, {report.Elapsed.TotalMilliseconds:0} ms" +
                     (report.IsRolledBack ? $", rolled back: {report.RollbackReason}" : string.Empty));

        SaveSettings();
        await LoadAsync();

        var summary = new ApplyReportViewModel(report, category.DisplayName,
            id => rowsBeforeApply.TryGetValue(id, out var row) ? row.Name : string.Empty);
        _dialogs.ShowApplyReport(summary);
    }

    private bool CanApply()
    {
        return !IsBusy && Document is { CanBeNumbered: true } && ChangeCount > 0 && _template.IsValid && InputError is null;
    }

    partial void OnSelectedCategoryChanged(CategoryDescriptor? oldValue, CategoryDescriptor? newValue)
    {
        ReloadCommand.NotifyCanExecuteChanged();
        if (_isApplyingSettings) return;

        if (oldValue is not null) StoreCategorySettings(oldValue);
        if (newValue is null) return;

        LoadCategorySettings(newValue);
        RunSafely(LoadAsync);
    }

    partial void OnSearchTextChanged(string value)
    {
        RefreshVisibleRows();
        if (Scope == ScopeMode.VisibleInTable) InvalidatePlan();
    }

    partial void OnTemplateTextChanged(string value)
    {
        ParseTemplate();
        Recalculate();
    }

    partial void OnStartNumberTextChanged(string value) => Recalculate();

    partial void OnToleranceTextChanged(string value) => InvalidatePlan();

    partial void OnSelectedOrderingChanged(OptionItem<OrderingKind> value) => InvalidatePlan();

    partial void OnScopeChanged(ScopeMode value)
    {
        InvalidatePlan();
        if (!_isApplyingSettings && value == ScopeMode.SelectedInModel) RunSafely(RefreshSelectionAsync);
    }

    private async Task LoadAsync()
    {
        var category = SelectedCategory;
        if (category is null || _isDisposed) return;

        var version = ++_loadVersion;
        using var busy = BeginBusy($"Загрузка: {category.DisplayName}…");
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var snapshot = await _gateway.LoadAsync(category.Key);
            if (version != _loadVersion) return;

            ApplySnapshot(snapshot);
            StatusText = $"Загружено элементов: {snapshot.Elements.Count:N0} за {stopwatch.Elapsed.TotalSeconds:0.00} с";
            _logger.Info($"Loaded {snapshot.Elements.Count} elements of '{category.Key}' from '{snapshot.Document.Title}' in {stopwatch.ElapsedMilliseconds} ms.");
        }
        catch (NumberingException exception)
        {
            if (version != _loadVersion) return;

            Document = null;
            ClearElements();
            DocumentWarning = exception.Message;
            StatusText = string.Empty;
        }
        catch (Exception exception)
        {
            if (version != _loadVersion) return;

            _logger.Error($"Cannot load the elements of '{category.Key}'.", exception);
            ClearElements();
            StatusText = string.Empty;
            _dialogs.ShowError("Не удалось загрузить элементы модели. Подробности записаны в журнал.");
        }
    }

    private void ApplySnapshot(CategorySnapshot snapshot)
    {
        if (Document?.Token != snapshot.Document.Token) _selectedIds = [];

        Document = snapshot.Document;
        DocumentWarning = snapshot.Document.IsReadOnly ? "Документ доступен только для чтения: записать номера нельзя." : null;
        IsModelChanged = false;

        _allRows = snapshot.Elements.Select(element => new ElementRowViewModel(element)).ToList();
        _rowsById = _allRows.ToDictionary(row => row.Id);
        TotalCount = _allRows.Count;
        UpdateSelectionCount();
        RefreshVisibleRows();
        InvalidatePlan();
    }

    private void ClearElements()
    {
        _allRows = [];
        _rowsById = new Dictionary<long, ElementRowViewModel>();
        TotalCount = 0;
        IsModelChanged = false;
        UpdateSelectionCount();
        RefreshVisibleRows();
        InvalidatePlan();
    }

    private void RefreshVisibleRows()
    {
        var query = SearchQuery.Parse(SearchText);
        VisibleRows = query.IsEmpty ? _allRows : _allRows.Where(row => row.Matches(query)).ToList();
    }

    private void ParseTemplate()
    {
        _template = _services.TemplateParser.Parse(TemplateText);
        TemplateError = JoinMessages(_template.Errors);
        TemplateWarning = JoinMessages(_template.Warnings);
    }

    private void InvalidatePlan()
    {
        _isPlanDirty = true;
        Recalculate();
    }

    private void Recalculate()
    {
        if (_isApplyingSettings) return;

        var startIsValid = TryParseStartNumber(out var startNumber);
        var toleranceIsValid = TryParseTolerance(out var tolerance);
        InputError = BuildInputError(startIsValid, toleranceIsValid);

        var scopeRows = GetScopeRows();
        ScopeCount = scopeRows.Count;

        if (_isPlanDirty && toleranceIsValid)
        {
            _plan = _services.Planner.Plan(scopeRows.Select(row => row.Snapshot), new NumberingOptions(SelectedOrdering.Value, tolerance));
            _isPlanDirty = false;
        }

        var template = _template.Template;
        _assignments = template is not null && startIsValid && !_isPlanDirty ? _plan.Render(template, startNumber) : [];

        var conflicts = _assignments.Count == 0
            ? new Dictionary<long, NumberingConflict>()
            : _services.ConflictDetector.Detect(_assignments, _allRows.Select(row => new ElementValue(row.Id, row.CurrentValue)));

        var newValues = new Dictionary<long, string>(_assignments.Count);
        foreach (var assignment in _assignments)
        {
            newValues[assignment.ElementId] = assignment.Value;
        }

        var changeCount = 0;
        foreach (var row in _allRows)
        {
            newValues.TryGetValue(row.Id, out var newValue);
            conflicts.TryGetValue(row.Id, out var conflict);
            row.Update(newValue, conflict);
            if (row.WillChange) changeCount++;
        }

        ChangeCount = changeCount;
        ConflictCount = conflicts.Count;
        ApplyCommand.NotifyCanExecuteChanged();
    }

    private IReadOnlyList<ElementRowViewModel> GetScopeRows()
    {
        return Scope == ScopeMode.VisibleInTable
            ? VisibleRows
            : _allRows.Where(row => _selectedIds.Contains(row.Id)).ToList();
    }

    private void UpdateSelectionCount()
    {
        SelectedInModelCount = _selectedIds.Count(_rowsById.ContainsKey);
    }

    private void LoadCategorySettings(CategoryDescriptor category)
    {
        var settings = _settings.GetCategory(category);
        var wasApplying = _isApplyingSettings;
        _isApplyingSettings = true;
        try
        {
            TemplateText = settings.Template;
            StartNumberText = settings.StartNumber.ToString(CultureInfo.CurrentCulture);
            ToleranceText = settings.ToleranceMm.ToString("0.###", CultureInfo.CurrentCulture);
            SelectedOrdering = OrderingChoices.FirstOrDefault(option => option.Value == settings.Ordering) ?? OrderingChoices[0];
        }
        finally
        {
            _isApplyingSettings = wasApplying;
        }

        ParseTemplate();
        InvalidatePlan();
    }

    private void StoreCategorySettings(CategoryDescriptor category)
    {
        var previous = _settings.GetCategory(category);
        _settings.SetCategory(category.Key, new CategoryNumberingSettings(
            string.IsNullOrWhiteSpace(TemplateText) ? previous.Template : TemplateText,
            TryParseStartNumber(out var startNumber) ? startNumber : previous.StartNumber,
            SelectedOrdering.Value,
            TryParseTolerance(out var tolerance) ? tolerance : previous.ToleranceMm));
    }

    private bool TryParseStartNumber(out int startNumber)
    {
        return int.TryParse(StartNumberText?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out startNumber) && startNumber >= 0;
    }

    private bool TryParseTolerance(out double tolerance)
    {
        var text = ToleranceText?.Trim().Replace(',', '.');
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out tolerance) &&
               tolerance is >= 0 and <= CategoryNumberingSettings.MaximumToleranceMm;
    }

    private static string? BuildInputError(bool startIsValid, bool toleranceIsValid)
    {
        var errors = new List<string>();
        if (!startIsValid) errors.Add("Начальный номер — целое число от 0.");
        if (!toleranceIsValid) errors.Add($"Допуск — число от 0 до {CategoryNumberingSettings.MaximumToleranceMm:N0} мм.");
        return errors.Count == 0 ? null : string.Join(" ", errors);
    }

    private static string? JoinMessages(IEnumerable<TemplateDiagnostic> diagnostics)
    {
        var messages = diagnostics.Select(diagnostic => diagnostic.Message).ToList();
        return messages.Count == 0 ? null : string.Join(Environment.NewLine, messages);
    }

    private void OnActiveDocumentChanged(object? sender, ActiveDocumentChangedEventArgs e)
    {
        _dispatcher.Post(() => RunSafely(() => HandleActiveDocumentChangedAsync(e.Document)));
    }

    private async Task HandleActiveDocumentChangedAsync(DocumentInfo? document)
    {
        if (_isDisposed) return;
        if (document is not null && document.Token == Document?.Token) return;

        _selectedIds = [];
        if (document is null)
        {
            _loadVersion++;
            Document = null;
            ClearElements();
            DocumentWarning = "Нет открытого проекта. Откройте проект Revit, и таблица заполнится автоматически.";
            return;
        }

        await LoadAsync();
        if (Scope == ScopeMode.SelectedInModel) await RefreshSelectionAsync();
    }

    private void OnDocumentModified(object? sender, DocumentModifiedEventArgs e)
    {
        _dispatcher.Post(() =>
        {
            if (!_isDisposed && e.DocumentToken == Document?.Token) IsModelChanged = true;
        });
    }

    private async void RunSafely(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception exception)
        {
            _logger.Error("Unexpected error in the numbering window.", exception);
            _dialogs.ShowError(UnexpectedErrorMessage);
        }
    }

    private BusyScope BeginBusy(string status, bool isDeterminate = false)
    {
        _busyCount++;
        IsBusy = true;
        StatusText = status;
        IsProgressIndeterminate = !isDeterminate;
        ProgressValue = 0;
        return new BusyScope(this);
    }

    private void EndBusy()
    {
        _busyCount = Math.Max(0, _busyCount - 1);
        if (_busyCount > 0) return;

        IsBusy = false;
        IsProgressIndeterminate = true;
    }

    private readonly struct BusyScope(NumberingViewModel owner) : IDisposable
    {
        public void Dispose() => owner.EndBusy();
    }
}
