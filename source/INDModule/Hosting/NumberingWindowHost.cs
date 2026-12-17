using System.Windows;
using System.Windows.Threading;
using INDModule.Core.Diagnostics;

namespace INDModule.Hosting;

/// <summary>
///     Keeps a single modeless window per Revit session on its own UI thread.
/// </summary>
/// <remarks>
///     <para>
///         Revit runs the API on its main thread, and long operations such as writing ten thousand parameters block it.
///         A window on the Revit thread would freeze for that time. Here the window has its own STA thread and
///         dispatcher, so it keeps repainting, scrolling and showing progress while Revit works.
///     </para>
///     <para>
///         The window is intentionally not owned by the Revit main window: an owner on another thread attaches the input
///         queues of both threads, and the window would freeze together with Revit again.
///     </para>
/// </remarks>
public sealed class NumberingWindowHost(Func<Window> createWindow, IAppLogger logger) : IDisposable
{
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan ShutdownTimeout = TimeSpan.FromSeconds(3);

    private readonly object _startSync = new();
    private readonly object _sync = new();
    private Dispatcher? _dispatcher;
    private Window? _window;

    /// <summary>
    ///     Shows the window, or activates it when it is already open.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window could not be created.</exception>
    public void Show()
    {
        lock (_startSync)
        {
            Dispatcher? dispatcher;
            lock (_sync)
            {
                dispatcher = _dispatcher;
            }

            if (dispatcher is not null)
            {
                dispatcher.BeginInvoke(new Action(ActivateWindow));
                return;
            }

            Exception? startupError = null;
            // TaskCompletionSource is not IDisposable, so the UI thread can signal after a timeout
            // without AccessToDisposedClosure on a ManualResetEventSlim owned by this method.
            var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var thread = new Thread(() => RunWindowThread(
                () => started.TrySetResult(),
                error =>
                {
                    startupError = error;
                    started.TrySetResult();
                }))
            {
                Name = "IND Numbering UI",
                IsBackground = true
            };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();

            if (!started.Task.Wait(StartupTimeout)) throw new InvalidOperationException("The numbering window did not start in time.");
            if (startupError is not null) throw new InvalidOperationException("Cannot create the numbering window.", startupError);
        }
    }

    /// <summary>
    ///     Closes the window, which saves its settings, and stops its thread.
    /// </summary>
    public void Dispose()
    {
        Dispatcher? dispatcher;
        lock (_sync)
        {
            dispatcher = _dispatcher;
        }

        if (dispatcher is null || dispatcher.HasShutdownStarted) return;

        try
        {
            dispatcher.Invoke(() => _window?.Close(), ShutdownTimeout);
        }
        catch (Exception exception)
        {
            logger.Warning("Cannot close the numbering window on shutdown.", exception);
        }
        finally
        {
            dispatcher.InvokeShutdown();
        }
    }

    private void RunWindowThread(Action signalStarted, Action<Exception> reportStartupError)
    {
        var dispatcher = Dispatcher.CurrentDispatcher;
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(dispatcher));
        dispatcher.UnhandledException += OnUnhandledException;

        try
        {
            var window = createWindow();
            window.Closed += (_, _) => dispatcher.BeginInvokeShutdown(DispatcherPriority.Background);

            lock (_sync)
            {
                _window = window;
                _dispatcher = dispatcher;
            }

            window.Show();
            signalStarted();
            Dispatcher.Run();
        }
        catch (Exception exception)
        {
            logger.Error("The numbering window thread failed.", exception);
            reportStartupError(exception);
        }
        finally
        {
            lock (_sync)
            {
                _window = null;
                _dispatcher = null;
            }
        }
    }

    private void ActivateWindow()
    {
        var window = _window;
        if (window is null) return;

        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();

        // Without an owner, Activate does not bring the window above Revit when Revit is in the foreground.
        var topmost = window.Topmost;
        window.Topmost = true;
        window.Topmost = topmost;
        window.Focus();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        logger.Error("Unhandled exception in the numbering window.", e.Exception);
        MessageBox.Show("Произошла непредвиденная ошибка. Подробности записаны в журнал.", "Нумерация элементов",
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
