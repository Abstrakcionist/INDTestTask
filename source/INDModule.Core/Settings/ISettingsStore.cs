namespace INDModule.Core.Settings;

/// <summary>
///     Loads and saves the numbering settings.
/// </summary>
public interface ISettingsStore
{
    /// <summary>
    ///     Loads the settings. Returns the defaults when the settings are missing or cannot be read.
    /// </summary>
    NumberingSettings Load();

    /// <summary>
    ///     Saves the settings.
    /// </summary>
    void Save(NumberingSettings settings);
}
