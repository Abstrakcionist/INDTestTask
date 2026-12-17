using System.Globalization;
using System.Text;

namespace INDModule.Core.Diagnostics;

/// <summary>
///     Writes diagnostic messages to daily log files.
/// </summary>
/// <remarks>
///     The logger is thread-safe and never throws: a failure to write a log must not break the operation being logged.
///     A third-party logging library is not used, because Revit loads its own versions of common libraries
///     into the same process and different add-ins then fail on version conflicts.
/// </remarks>
public sealed class FileAppLogger : IAppLogger
{
    private const string FilePrefix = "numbering-";
    private readonly string _directory;
    private readonly object _sync = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="FileAppLogger" /> class and removes outdated log files.
    /// </summary>
    /// <param name="directory">The folder of the log files.</param>
    /// <param name="retentionDays">The number of days log files are kept.</param>
    public FileAppLogger(string directory, int retentionDays = 14)
    {
        _directory = directory;
        DeleteOutdatedFiles(retentionDays);
    }

    /// <summary>
    ///     Gets the path of the current log file.
    /// </summary>
    public string CurrentFilePath => Path.Combine(_directory, $"{FilePrefix}{DateTime.Now:yyyyMMdd}.log");

    /// <inheritdoc />
    public void Info(string message) => Write("INFO", message, null);

    /// <inheritdoc />
    public void Warning(string message, Exception? exception = null) => Write("WARN", message, exception);

    /// <inheritdoc />
    public void Error(string message, Exception? exception = null) => Write("ERROR", message, exception);

    private void Write(string level, string message, Exception? exception)
    {
        var builder = new StringBuilder()
            .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture))
            .Append(" [").Append(level).Append("] ")
            .Append('[').Append(Environment.CurrentManagedThreadId).Append("] ")
            .AppendLine(message);

        if (exception is not null) builder.AppendLine(exception.ToString());

        try
        {
            lock (_sync)
            {
                Directory.CreateDirectory(_directory);
                File.AppendAllText(CurrentFilePath, builder.ToString(), Encoding.UTF8);
            }
        }
        catch (Exception writeException) when (writeException is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.WriteLine($"Cannot write the log: {writeException.Message}");
        }
    }

    private void DeleteOutdatedFiles(int retentionDays)
    {
        try
        {
            if (!Directory.Exists(_directory)) return;

            var threshold = DateTime.Now.AddDays(-retentionDays);
            foreach (var file in Directory.EnumerateFiles(_directory, $"{FilePrefix}*.log"))
            {
                if (File.GetLastWriteTime(file) < threshold) File.Delete(file);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.WriteLine($"Cannot clean the logs: {exception.Message}");
        }
    }
}
