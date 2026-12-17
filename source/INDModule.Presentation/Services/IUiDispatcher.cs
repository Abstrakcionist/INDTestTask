namespace INDModule.Presentation.Services;

/// <summary>
///     Runs actions on the UI thread.
/// </summary>
public interface IUiDispatcher
{
    /// <summary>
    ///     Queues the action to run on the UI thread and returns immediately.
    /// </summary>
    void Post(Action action);
}
