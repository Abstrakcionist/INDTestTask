using INDModule.Core.Model;
using INDModule.Core.Settings;
using INDModule.Core.Writing;
using INDModule.Presentation.ViewModels;
using static INDModule.Tests.TestElements;

namespace INDModule.Tests.Presentation;

public sealed class NumberingViewModelTests
{
    private readonly ViewModelFixture _fixture = new();

    public NumberingViewModelTests()
    {
        _fixture.Gateway.Elements["doors"] =
        [
            At(1, 0, 0, Level1, "старый"),
            At(2, 1000, 0, Level1),
            At(3, 0, 0, Level2),
            At(4, 1000, 0, Level2, "Д-Этаж 2-01")
        ];
        _fixture.Gateway.Elements["rooms"] = [At(10, 0, 0, Level1)];
    }

    [Test]
    public async Task Initialize_LoadsElementsAndPreviewsNewValues()
    {
        var viewModel = await CreateInitializedAsync();

        await Assert.That(viewModel.TotalCount).IsEqualTo(4);
        await Assert.That(viewModel.SelectedCategory).IsEqualTo(FakeCategoryCatalog.Doors);
        await Assert.That(NewValues(viewModel)).IsEqualTo("1=Д-Этаж 1-01;2=Д-Этаж 1-02;3=Д-Этаж 2-01;4=Д-Этаж 2-02");
        await Assert.That(_fixture.Monitor.HasSubscribers).IsTrue();
    }

    [Test]
    public async Task Search_FiltersRowsAndNumbersOnlyVisibleOnes()
    {
        var viewModel = await CreateInitializedAsync();

        viewModel.SearchText = "ЭТАЖ 2";

        await Assert.That(viewModel.ScopeCount).IsEqualTo(2);
        await Assert.That(NewValues(viewModel)).IsEqualTo("3=Д-Этаж 2-01;4=Д-Этаж 2-02");

        viewModel.SearchText = string.Empty;
        await Assert.That(NewValues(viewModel)).IsEqualTo("1=Д-Этаж 1-01;2=Д-Этаж 1-02;3=Д-Этаж 2-01;4=Д-Этаж 2-02");
    }

    [Test]
    public async Task Template_ChangesUpdatePreviewOnEveryEdit()
    {
        var viewModel = await CreateInitializedAsync();

        viewModel.TemplateText = "{N:000}/{Уровень}";

        await Assert.That(viewModel.VisibleRows[0].NewValue).IsEqualTo("001/Этаж 1");
    }

    [Test]
    public async Task Template_WithError_ShowsErrorAndDisablesApply()
    {
        var viewModel = await CreateInitializedAsync();

        viewModel.TemplateText = "Д-{Этаж}-{N}";

        await Assert.That(viewModel.HasTemplateError).IsTrue();
        await Assert.That(viewModel.TemplateError).Contains("неизвестная подстановка");
        await Assert.That(viewModel.VisibleRows.All(row => row.NewValue.Length == 0)).IsTrue();
        await Assert.That(viewModel.ApplyCommand.CanExecute(null)).IsFalse();
    }

    [Test]
    public async Task InvalidStartNumber_ShowsInputError()
    {
        var viewModel = await CreateInitializedAsync();

        viewModel.StartNumberText = "-3";

        await Assert.That(viewModel.InputError).IsNotNull();
        await Assert.That(viewModel.ApplyCommand.CanExecute(null)).IsFalse();
    }

    [Test]
    public async Task SelectionScope_NumbersOnlySelectedElements()
    {
        _fixture.Gateway.Selection.UnionWith([2, 3, 999]);
        var viewModel = await CreateInitializedAsync();

        viewModel.IsSelectionScope = true;
        await WaitUntil(() => viewModel.SelectedInModelCount == 2);

        await Assert.That(viewModel.ScopeCount).IsEqualTo(2);
        await Assert.That(NewValues(viewModel)).IsEqualTo("1=;2=Д-Этаж 1-01;3=Д-Этаж 2-01;4=");
    }

    [Test]
    public async Task Conflicts_WithElementOutsideScope_AreCounted()
    {
        var viewModel = await CreateInitializedAsync();

        viewModel.SearchText = "Этаж 1";
        viewModel.TemplateText = "Д-Этаж 2-{N:00}";

        var conflicted = viewModel.VisibleRows.Single(row => row.HasConflict);
        await Assert.That(viewModel.ConflictCount).IsEqualTo(1);
        await Assert.That(conflicted.Id).IsEqualTo(1);
        await Assert.That(conflicted.State).IsEqualTo("Конфликт");
        await Assert.That(conflicted.ConflictDescription).Contains("вне охвата: 4");
    }

    [Test]
    public async Task Apply_SendsAssignmentsForActiveDocumentAndReloadsActualValues()
    {
        var viewModel = await CreateInitializedAsync();
        var loadsBefore = _fixture.Gateway.LoadCount;

        await viewModel.ApplyCommand.ExecuteAsync(null);

        var request = _fixture.Gateway.AppliedRequests.Single();
        await Assert.That(request.DocumentToken).IsEqualTo(_fixture.Gateway.ActiveDocument!.Token);
        await Assert.That(request.Assignments.Count).IsEqualTo(4);
        await Assert.That(request.ConflictPolicy).IsEqualTo(ConflictPolicyKind.SkipConflicting);
        await Assert.That(_fixture.Gateway.LoadCount).IsEqualTo(loadsBefore + 1);
        await Assert.That(viewModel.VisibleRows[0].CurrentValue).IsEqualTo("Д-Этаж 1-01");
        await Assert.That(viewModel.ChangeCount).IsEqualTo(0);
        await Assert.That(_fixture.Dialogs.Reports.Count).IsEqualTo(1);
        await Assert.That(_fixture.Settings.SaveCount).IsEqualTo(1);
    }

    [Test]
    public async Task Apply_WriteAnywayWithConflicts_AsksForConfirmation()
    {
        var viewModel = await CreateInitializedAsync();
        viewModel.SearchText = "Этаж 1";
        viewModel.TemplateText = "Д-Этаж 2-{N:00}";
        viewModel.SelectedConflictPolicy = viewModel.ConflictPolicyOptions.Single(option => option.Value == ConflictPolicyKind.WriteAnyway);
        _fixture.Dialogs.ConfirmResult = false;

        await viewModel.ApplyCommand.ExecuteAsync(null);

        await Assert.That(_fixture.Dialogs.ConfirmCount).IsEqualTo(1);
        await Assert.That(_fixture.Gateway.AppliedRequests.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Apply_DocumentChangedMeanwhile_ShowsMessageAndDoesNotWrite()
    {
        var viewModel = await CreateInitializedAsync();
        _fixture.Gateway.ActiveDocument = new DocumentInfo(Guid.NewGuid(), "Другой.rvt", false, false);

        await viewModel.ApplyCommand.ExecuteAsync(null);

        await Assert.That(_fixture.Gateway.AppliedRequests.Count).IsEqualTo(0);
        await Assert.That(_fixture.Dialogs.Errors.Single()).Contains("Активный документ изменился");
        await Assert.That(viewModel.DocumentTitle).IsEqualTo("Другой.rvt");
    }

    [Test]
    public async Task Apply_RolledBackReport_IsShownAsFailure()
    {
        _fixture.Gateway.OnApply = _ => new ApplyReport(0, 0, [new SkippedElement(1, SkipReason.InGroup, "В группе")], 0, TimeSpan.Zero, "Ошибка Revit");
        var viewModel = await CreateInitializedAsync();

        await viewModel.ApplyCommand.ExecuteAsync(null);

        var report = _fixture.Dialogs.Reports.Single();
        await Assert.That(report.IsRolledBack).IsTrue();
        await Assert.That(report.Summary).Contains("Ошибка Revit");
        await Assert.That(report.Skipped.Single().Name).IsEqualTo("Элемент 1");
    }

    [Test]
    public async Task ActiveDocumentChanged_ReloadsTableForNewDocument()
    {
        var viewModel = await CreateInitializedAsync();
        var other = new DocumentInfo(Guid.NewGuid(), "Корпус Б.rvt", false, false);
        _fixture.Gateway.ActiveDocument = other;
        _fixture.Gateway.Elements["doors"] = [At(50, 0, 0)];

        _fixture.Monitor.RaiseActiveDocumentChanged(other);
        await WaitUntil(() => viewModel.TotalCount == 1);

        await Assert.That(viewModel.DocumentTitle).IsEqualTo("Корпус Б.rvt");
    }

    [Test]
    public async Task ActiveDocumentClosed_ClearsTableAndDisablesApply()
    {
        var viewModel = await CreateInitializedAsync();

        _fixture.Gateway.ActiveDocument = null;
        _fixture.Monitor.RaiseActiveDocumentChanged(null);

        await Assert.That(viewModel.TotalCount).IsEqualTo(0);
        await Assert.That(viewModel.Document).IsNull();
        await Assert.That(viewModel.DocumentWarning).IsNotNull();
        await Assert.That(viewModel.ApplyCommand.CanExecute(null)).IsFalse();
    }

    [Test]
    public async Task DocumentModifiedOutside_MarksTableAsOutdated()
    {
        var viewModel = await CreateInitializedAsync();

        _fixture.Monitor.RaiseDocumentModified(Guid.NewGuid());
        await Assert.That(viewModel.IsModelChanged).IsFalse();

        _fixture.Monitor.RaiseDocumentModified(viewModel.Document!.Token);
        await Assert.That(viewModel.IsModelChanged).IsTrue();
    }

    [Test]
    public async Task NoDocumentOnStart_ShowsWarningWithoutErrorDialog()
    {
        _fixture.Gateway.ActiveDocument = null;

        var viewModel = await CreateInitializedAsync();

        await Assert.That(viewModel.DocumentWarning).IsEqualTo("Нет открытого проекта.");
        await Assert.That(_fixture.Dialogs.Errors.Count).IsEqualTo(0);
    }

    [Test]
    public async Task CategorySwitch_KeepsSettingsOfEachCategory()
    {
        var viewModel = await CreateInitializedAsync();
        viewModel.TemplateText = "ДВ-{Уровень}-{N}";

        viewModel.SelectedCategory = FakeCategoryCatalog.Rooms;
        await WaitUntil(() => viewModel.TotalCount == 1);
        await Assert.That(viewModel.TemplateText).IsEqualTo(FakeCategoryCatalog.Rooms.DefaultTemplate);

        viewModel.SelectedCategory = FakeCategoryCatalog.Doors;
        await WaitUntil(() => viewModel.TotalCount == 4);
        await Assert.That(viewModel.TemplateText).IsEqualTo("ДВ-{Уровень}-{N}");
    }

    [Test]
    public async Task SaveSettings_StoresPreferencesAndRestoresThemNextTime()
    {
        var viewModel = await CreateInitializedAsync();
        viewModel.SelectedCategory = FakeCategoryCatalog.Rooms;
        viewModel.TemplateText = "П{N:000}-{Уровень}";
        viewModel.ToleranceText = "250,5";
        viewModel.SaveSettings();

        var restored = await CreateInitializedAsync();

        await Assert.That(restored.SelectedCategory).IsEqualTo(FakeCategoryCatalog.Rooms);
        await Assert.That(restored.TemplateText).IsEqualTo("П{N:000}-{Уровень}");
        await Assert.That(_fixture.Settings.Stored.GetCategory(FakeCategoryCatalog.Rooms).ToleranceMm).IsEqualTo(250.5);
    }

    [Test]
    public async Task ReadOnlyDocument_DisablesApply()
    {
        _fixture.Gateway.ActiveDocument = new DocumentInfo(Guid.NewGuid(), "Архив.rvt", true, false);

        var viewModel = await CreateInitializedAsync();

        await Assert.That(viewModel.DocumentWarning).IsNotNull();
        await Assert.That(viewModel.ApplyCommand.CanExecute(null)).IsFalse();
    }

    [Test]
    public async Task Dispose_UnsubscribesFromMonitor()
    {
        var viewModel = await CreateInitializedAsync();

        viewModel.Dispose();

        await Assert.That(_fixture.Monitor.HasSubscribers).IsFalse();
    }

    private async Task<NumberingViewModel> CreateInitializedAsync()
    {
        var viewModel = _fixture.Create();
        await viewModel.InitializeAsync();
        return viewModel;
    }

    private static string NewValues(NumberingViewModel viewModel)
    {
        return string.Join(";", viewModel.VisibleRows.OrderBy(row => row.Id).Select(row => $"{row.Id}={row.NewValue}"));
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        for (var attempt = 0; attempt < 100 && !condition(); attempt++)
        {
            await Task.Delay(10);
        }
    }
}
