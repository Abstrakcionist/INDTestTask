using Autodesk.Revit.UI;

namespace INDModule.Revit;

/// <summary>
///     Runs work in the Revit API context from any thread.
/// </summary>
public interface IRevitApiDispatcher
{
    /// <summary>
    ///     Queues the work to run in the Revit API context.
    /// </summary>
    /// <param name="work">The work; it receives the Revit application.</param>
    /// <param name="cancellationToken">Cancels the work if it has not started yet.</param>
    /// <returns>The task that completes with the result of the work; continuations never run on the Revit thread.</returns>
    Task<T> InvokeAsync<T>(Func<UIApplication, T> work, CancellationToken cancellationToken = default);
}
