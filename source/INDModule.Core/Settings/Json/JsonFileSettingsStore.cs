using System.Globalization;
using System.Runtime.Serialization.Json;
using System.Text;
using INDModule.Core.Diagnostics;

namespace INDModule.Core.Settings.Json;

/// <summary>
///     Stores the numbering settings in a JSON file.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item>
///             The serializer built into .NET Framework and .NET is used, so no JSON library is loaded into the Revit
///             process, where Revit and other add-ins bring their own versions of Newtonsoft.Json and System.Text.Json.
///         </item>
///         <item>The file is written to a temporary file first and then replaced, so a crash never leaves a broken file.</item>
///         <item>A broken file is kept next to the settings for analysis and the defaults are used.</item>
///     </list>
/// </remarks>
public sealed class JsonFileSettingsStore(string filePath, IAppLogger logger) : ISettingsStore
{
    private static readonly DataContractJsonSerializer Serializer = new(typeof(SettingsDocument));

    /// <inheritdoc />
    public NumberingSettings Load()
    {
        if (!File.Exists(filePath)) return new NumberingSettings();

        try
        {
            using var stream = File.OpenRead(filePath);
            var document = (SettingsDocument?)Serializer.ReadObject(stream);
            return document is null ? new NumberingSettings() : SettingsDocumentMapper.FromDocument(document);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            logger.Warning($"Cannot read the settings file '{filePath}'. The default settings are used.", exception);
            QuarantineBrokenFile();
            return new NumberingSettings();
        }
    }

    /// <inheritdoc />
    public void Save(NumberingSettings settings)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        var temporaryPath = filePath + ".tmp";
        using (var stream = File.Create(temporaryPath))
        using (var writer = JsonReaderWriterFactory.CreateJsonWriter(stream, new UTF8Encoding(false), false, true, "  "))
        {
            Serializer.WriteObject(writer, SettingsDocumentMapper.ToDocument(settings));
        }

        if (File.Exists(filePath))
        {
            File.Replace(temporaryPath, filePath, null);
        }
        else
        {
            File.Move(temporaryPath, filePath);
        }
    }

    private void QuarantineBrokenFile()
    {
        try
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            File.Move(filePath, Path.ChangeExtension(filePath, $".broken-{timestamp}.json"));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            logger.Warning($"Cannot move the broken settings file '{filePath}'.", exception);
        }
    }
}
