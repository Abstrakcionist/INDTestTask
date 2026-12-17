using System.Windows.Threading;
using INDModule.Presentation.Services;

namespace INDModule.Views.Services;

/// <summary>
///     Runs actions on the thread of the numbering window.
/// </summary>
public sealed class WpfUiDispatcher(Dispatcher dispatcher) : IUiDispatcher
{
    /// <inheritdoc />
    public void Post(Action action)
    {
        if (dispatcher.HasShutdownStarted) return;
        dispatcher.BeginInvoke(action);
    }
}
