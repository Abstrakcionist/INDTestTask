namespace INDModule.Core.Diagnostics;

/// <summary>
///     Represents a logger that discards all messages.
/// </summary>
public sealed class NullAppLogger : IAppLogger
{
    /// <summary>
    ///     Gets the shared instance of the logger.
    /// </summary>
    public static NullAppLogger Instance { get; } = new();

    /// <inheritdoc />
    public void Info(string message)
    {
    }

    /// <inheritdoc />
    public void Warning(string message, Exception? exception = null)
    {
    }

    /// <inheritdoc />
    public void Error(string message, Exception? exception = null)
    {
    }
}
