using INDModule.Core.Diagnostics;
using INDModule.Core.Elements;
using INDModule.Core.Model;
using INDModule.Core.Settings;
using INDModule.Presentation.Services;
using INDModule.Presentation.ViewModels;

namespace INDModule.Tests.Presentation;

internal sealed class FakeModelGateway : IModelGateway
{
    public DocumentInfo? ActiveDocument { get; set; } = new(Guid.NewGuid(), "Проект.rvt", false, false);
    public Dictionary<string, List<ElementSnapshot>> Elements { get; } = new();
    public HashSet<long> Selection { get; } = [];
    public List<ApplyRequest> AppliedRequests { get; } = [];
    public Func<ApplyRequest, ApplyReport>? OnApply { get; set; }
    public int LoadCount { get; private set; }

    public Task<DocumentInfo?> GetActiveDocumentAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ActiveDocument);
    }

    public Task<CategorySnapshot> LoadAsync(string categoryKey, CancellationToken cancellationToken = default)
    {
        LoadCount++;
        if (ActiveDocument is null) throw new NumberingException("Нет открытого проекта.");

        var elements = Elements.TryGetValue(categoryKey, out var list) ? list.ToList() : [];
        return Task.FromResult(new CategorySnapshot(ActiveDocument, categoryKey, elements));
    }

    public Task<IReadOnlyCollection<long>> GetSelectedElementIdsAsync(Guid documentToken, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyCollection<long>>(Selection.ToList());
    }

    public Task<ApplyReport> ApplyAsync(ApplyRequest request, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        if (ActiveDocument is null || ActiveDocument.Token != request.DocumentToken)
        {
            throw new NumberingException("Активный документ изменился.");
        }

        AppliedRequests.Add(request);
        var report = OnApply?.Invoke(request) ?? WriteAll(request);
        return Task.FromResult(report);
    }

    private ApplyReport WriteAll(ApplyRequest request)
    {
        var elements = Elements[request.CategoryKey];
        foreach (var assignment in request.Assignments)
        {
            var index = elements.FindIndex(element => element.Id == assignment.ElementId);
            elements[index] = elements[index] with { CurrentValue = assignment.Value };
        }

        return new ApplyReport(request.Assignments.Count, 0, [], 0, TimeSpan.FromMilliseconds(5));
    }
}

internal sealed class FakeDocumentMonitor : IActiveDocumentMonitor
{
    public event EventHandler<ActiveDocumentChangedEventArgs>? ActiveDocumentChanged;
    public event EventHandler<DocumentModifiedEventArgs>? DocumentModified;

    public bool HasSubscribers => ActiveDocumentChanged is not null && DocumentModified is not null;

    public void RaiseActiveDocumentChanged(DocumentInfo? document)
    {
        ActiveDocumentChanged?.Invoke(this, new ActiveDocumentChangedEventArgs(document));
    }

    public void RaiseDocumentModified(Guid token)
    {
        DocumentModified?.Invoke(this, new DocumentModifiedEventArgs(token));
    }
}

internal sealed class InMemorySettingsStore : ISettingsStore
{
    public NumberingSettings Stored { get; set; } = new();
    public int SaveCount { get; private set; }

    public NumberingSettings Load() => Stored;

    public void Save(NumberingSettings settings)
    {
        Stored = settings;
        SaveCount++;
    }
}

internal sealed class ImmediateDispatcher : IUiDispatcher
{
    public void Post(Action action) => action();
}

internal sealed class RecordingDialogService : IDialogService
{
    public List<string> Errors { get; } = [];
    public List<ApplyReportViewModel> Reports { get; } = [];
    public bool ConfirmResult { get; set; } = true;
    public int ConfirmCount { get; private set; }

    public void ShowError(string message) => Errors.Add(message);

    public bool Confirm(string message)
    {
        ConfirmCount++;
        return ConfirmResult;
    }

    public void ShowApplyReport(ApplyReportViewModel report) => Reports.Add(report);
}

internal sealed class FakeCategoryCatalog : ICategoryCatalog
{
    public static readonly CategoryDescriptor Doors = new("doors", "Двери", "Марка", "Д-{Уровень}-{N:00}");
    public static readonly CategoryDescriptor Rooms = new("rooms", "Помещения", "Номер", "{Уровень}.{N:00}");

    public IReadOnlyList<CategoryDescriptor> Categories { get; } = [Doors, Rooms];
}

internal sealed class ViewModelFixture
{
    public FakeModelGateway Gateway { get; } = new();
    public FakeDocumentMonitor Monitor { get; } = new();
    public InMemorySettingsStore Settings { get; } = new();
    public RecordingDialogService Dialogs { get; } = new();

    public NumberingViewModel Create()
    {
        return new NumberingViewModel(Gateway, Monitor, new FakeCategoryCatalog(), Settings, NumberingServices.CreateDefault(),
            new ImmediateDispatcher(), Dialogs, NullAppLogger.Instance);
    }
}
