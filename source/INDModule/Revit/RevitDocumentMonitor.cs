using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using INDModule.Core.Diagnostics;
using INDModule.Core.Model;

namespace INDModule.Revit;

/// <summary>
///     Translates Revit application events into changes of the active document.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item>Activating a view of another document makes that document active.</item>
///         <item>
///             Closing the active document reports that no document is active; if another document is open, Revit
///             activates its view right after and the monitor reports it.
///         </item>
///         <item>Transactions of the add-in itself are not reported as outside modifications.</item>
///     </list>
/// </remarks>
public sealed class RevitDocumentMonitor : IActiveDocumentMonitor, IDisposable
{
    private readonly UIControlledApplication _application;
    private readonly DocumentRegistry _registry;
    private readonly IAppLogger _logger;
    private readonly Dictionary<int, Guid> _closingDocuments = new();
    private Guid? _activeToken;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RevitDocumentMonitor" /> class and subscribes to Revit events.
    /// </summary>
    public RevitDocumentMonitor(UIControlledApplication application, DocumentRegistry registry, IAppLogger logger)
    {
        _application = application;
        _registry = registry;
        _logger = logger;

        _application.ViewActivated += OnViewActivated;
        _application.ControlledApplication.DocumentClosing += OnDocumentClosing;
        _application.ControlledApplication.DocumentClosed += OnDocumentClosed;
        _application.ControlledApplication.DocumentChanged += OnDocumentChanged;
    }

    /// <inheritdoc />
    public event EventHandler<ActiveDocumentChangedEventArgs>? ActiveDocumentChanged;

    /// <inheritdoc />
    public event EventHandler<DocumentModifiedEventArgs>? DocumentModified;

    /// <inheritdoc />
    public void Dispose()
    {
        _application.ViewActivated -= OnViewActivated;
        _application.ControlledApplication.DocumentClosing -= OnDocumentClosing;
        _application.ControlledApplication.DocumentClosed -= OnDocumentClosed;
        _application.ControlledApplication.DocumentChanged -= OnDocumentChanged;
    }

    private void OnViewActivated(object? sender, ViewActivatedEventArgs e)
    {
        Guard(() =>
        {
            var document = e.Document;
            var info = _registry.Describe(document);
            if (info.Token == _activeToken) return;

            _activeToken = info.Token;
            ActiveDocumentChanged?.Invoke(this, new ActiveDocumentChangedEventArgs(info));
        });
    }

    private void OnDocumentClosing(object? sender, DocumentClosingEventArgs e)
    {
        Guard(() =>
        {
            var token = _registry.FindToken(e.Document);
            if (token is not null) _closingDocuments[e.DocumentId] = token.Value;
        });
    }

    private void OnDocumentClosed(object? sender, DocumentClosedEventArgs e)
    {
        Guard(() =>
        {
            if (!_closingDocuments.TryGetValue(e.DocumentId, out var token)) return;

            _closingDocuments.Remove(e.DocumentId);
            if (e.Status != RevitAPIEventStatus.Succeeded || token != _activeToken) return;

            _activeToken = null;
            ActiveDocumentChanged?.Invoke(this, new ActiveDocumentChangedEventArgs(null));
        });
    }

    private void OnDocumentChanged(object? sender, DocumentChangedEventArgs e)
    {
        if (DocumentModified is null) return;

        Guard(() =>
        {
            if (e.GetTransactionNames().Any(RevitModelGateway.IsOwnTransaction)) return;

            var token = _registry.FindToken(e.GetDocument());
            if (token is not null) DocumentModified?.Invoke(this, new DocumentModifiedEventArgs(token.Value));
        });
    }

    private void Guard(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            _logger.Error("Cannot process a Revit document event.", exception);
        }
    }
}
