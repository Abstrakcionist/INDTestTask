namespace INDModule.Core.Diagnostics;

/// <summary>
///     Writes diagnostic messages of the add-in.
/// </summary>
public interface IAppLogger
{
    /// <summary>
    ///     Writes an informational message, such as an operation timing.
    /// </summary>
    void Info(string message);

    /// <summary>
    ///     Writes a message about a recoverable problem.
    /// </summary>
    void Warning(string message, Exception? exception = null);

    /// <summary>
    ///     Writes a message about a failed operation.
    /// </summary>
    void Error(string message, Exception? exception = null);
}
