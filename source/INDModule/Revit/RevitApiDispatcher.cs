using System.Collections.Concurrent;
using Autodesk.Revit.UI;
using INDModule.Core.Diagnostics;
using INDModule.Core.Model;

namespace INDModule.Revit;

/// <summary>
///     Runs work in the Revit API context through an external event.
/// </summary>
/// <remarks>
///     <para>
///         The Revit API may be used only from the Revit thread while Revit expects it. A modeless window runs on its own
///         thread, so it queues work here and awaits the result. One external event drains the whole queue, so requests
///         raised while the event is pending are not lost.
///     </para>
///     <para>
///         Tasks are completed with <see cref="TaskCreationOptions.RunContinuationsAsynchronously" />: continuations of
///         the window never run on the Revit thread and never block it.
///     </para>
///     <para>Must be created in the Revit API context, for example in <c>OnStartup</c>.</para>
/// </remarks>
public sealed class RevitApiDispatcher : IRevitApiDispatcher, IExternalEventHandler, IDisposable
{
    private readonly ConcurrentQueue<IWorkItem> _queue = new();
    private readonly ExternalEvent _externalEvent;
    private readonly IAppLogger _logger;
    private volatile bool _isDisposed;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RevitApiDispatcher" /> class.
    /// </summary>
    public RevitApiDispatcher(IAppLogger logger)
    {
        _logger = logger;
        _externalEvent = ExternalEvent.Create(this);
    }

    /// <inheritdoc />
    public Task<T> InvokeAsync<T>(Func<UIApplication, T> work, CancellationToken cancellationToken = default)
    {
        if (_isDisposed) return Task.FromException<T>(new NumberingException("Revit завершает работу."));

        var item = new WorkItem<T>(work, cancellationToken);
        _queue.Enqueue(item);

        var request = _externalEvent.Raise();
        if (request is ExternalEventRequest.Denied or ExternalEventRequest.TimedOut)
        {
            _logger.Warning($"Revit rejected the external event request: {request}.");
            item.Fail(new NumberingException("Revit сейчас не может выполнить запрос. Завершите текущую команду Revit и повторите."));
        }

        return item.Completion;
    }

    /// <inheritdoc />
    public void Execute(UIApplication app)
    {
        while (_queue.TryDequeue(out var item))
        {
            item.Run(app);
        }
    }

    /// <inheritdoc />
    public string GetName() => "IND: нумерация элементов";

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed) return;

        _isDisposed = true;
        _externalEvent.Dispose();
        while (_queue.TryDequeue(out var item))
        {
            item.Fail(new NumberingException("Revit завершает работу."));
        }
    }

    private interface IWorkItem
    {
        void Run(UIApplication app);

        void Fail(Exception exception);
    }

    private sealed class WorkItem<T>(Func<UIApplication, T> work, CancellationToken cancellationToken) : IWorkItem
    {
        private readonly TaskCompletionSource<T> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<T> Completion => _completion.Task;

        public void Run(UIApplication app)
        {
            if (_completion.Task.IsCompleted) return;
            if (cancellationToken.IsCancellationRequested)
            {
                _completion.TrySetCanceled(cancellationToken);
                return;
            }

            try
            {
                _completion.TrySetResult(work(app));
            }
            catch (Exception exception)
            {
                _completion.TrySetException(exception);
            }
        }

        public void Fail(Exception exception) => _completion.TrySetException(exception);
    }
}
