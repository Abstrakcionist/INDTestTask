using System.Windows.Threading;
using Autodesk.Revit.UI;
using INDModule.Core.Conflicts;
using INDModule.Core.Diagnostics;
using INDModule.Core.Settings.Json;
using INDModule.Core.Writing;
using INDModule.Hosting;
using INDModule.Presentation.Services;
using INDModule.Presentation.ViewModels;
using INDModule.Revit;
using INDModule.Revit.Categories;
using INDModule.Revit.Reading;
using INDModule.Revit.Writing;
using INDModule.Views;
using INDModule.Views.Services;

namespace INDModule;

/// <summary>
///     Composes the numbering feature and controls its lifetime in the Revit session.
/// </summary>
/// <remarks>
///     This is the composition root: dependencies are wired by hand here, without a container, because the graph is
///     small and Revit already loads its own versions of popular DI libraries into the process.
/// </remarks>
public sealed class NumberingModule : IDisposable
{
    private readonly IAppLogger _logger;
    private readonly RevitApiDispatcher _apiDispatcher;
    private readonly RevitDocumentMonitor _monitor;
    private readonly NumberingWindowHost _windowHost;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberingModule" /> class.
    /// </summary>
    /// <remarks>Must be called in the Revit API context, for example in <c>OnStartup</c>.</remarks>
    public NumberingModule(UIControlledApplication application)
    {
        _logger = new FileAppLogger(AppPaths.LogsDirectory);

        var registry = new DocumentRegistry();
        var catalog = new RevitCategoryCatalog();
        var settingsStore = new JsonFileSettingsStore(AppPaths.SettingsFile, _logger);

        _apiDispatcher = new RevitApiDispatcher(_logger);
        _monitor = new RevitDocumentMonitor(application, registry, _logger);

        var gateway = new RevitModelGateway(
            _apiDispatcher,
            registry,
            catalog,
            new ElementSnapshotReader(),
            new ElementNumberWriter(_logger),
            new WritePlanBuilder(new ConflictDetector()),
            _logger);

        _windowHost = new NumberingWindowHost(() =>
        {
            var dialogs = new WpfDialogService();
            var viewModel = new NumberingViewModel(gateway, _monitor, catalog, settingsStore, NumberingServices.CreateDefault(),
                new WpfUiDispatcher(Dispatcher.CurrentDispatcher), dialogs, _logger);

            var view = new NumberingView(viewModel);
            dialogs.Owner = view;
            return view;
        }, _logger);

        _logger.Info($"Numbering module started in Revit {application.ControlledApplication.VersionNumber}.");
    }

    /// <summary>
    ///     Shows the numbering window, or activates it when it is already open.
    /// </summary>
    public void ShowWindow()
    {
        try
        {
            _windowHost.Show();
        }
        catch (Exception exception)
        {
            _logger.Error("Cannot show the numbering window.", exception);
            TaskDialog.Show("Нумерация элементов", "Не удалось открыть окно нумерации. Подробности записаны в журнал:\n" + AppPaths.LogsDirectory);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _windowHost.Dispose();
        _monitor.Dispose();
        _apiDispatcher.Dispose();
        _logger.Info("Numbering module stopped.");
    }
}
