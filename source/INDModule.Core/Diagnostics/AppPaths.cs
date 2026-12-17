namespace INDModule.Core.Diagnostics;

/// <summary>
///     Provides the locations of the files the add-in creates on the user machine.
/// </summary>
/// <remarks>
///     Files are stored in the roaming profile of the user, so the settings follow the user between workstations
///     in domain environments and are never written into the model.
/// </remarks>
public static class AppPaths
{
    /// <summary>
    ///     Gets the root folder of the add-in data.
    /// </summary>
    public static string DataDirectory { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "INDTeskTask", "Numbering");

    /// <summary>
    ///     Gets the path of the settings file.
    /// </summary>
    public static string SettingsFile { get; } = Path.Combine(DataDirectory, "settings.json");

    /// <summary>
    ///     Gets the folder of the log files.
    /// </summary>
    public static string LogsDirectory { get; } = Path.Combine(DataDirectory, "Logs");
}
