using INDModule.Core.Diagnostics;
using INDModule.Core.Elements;
using INDModule.Core.Ordering;
using INDModule.Core.Settings;
using INDModule.Core.Settings.Json;
using INDModule.Core.Writing;

namespace INDModule.Core.Tests.Settings;

public sealed class JsonFileSettingsStoreTests
{
    private static readonly CategoryDescriptor Doors = new("doors", "Двери", "Марка", "Д-{Уровень}-{N:000}");

    [Test]
    public async Task Load_MissingFile_ReturnsDefaults()
    {
        using var directory = new TemporaryDirectory();
        var store = new JsonFileSettingsStore(directory.File("settings.json"), NullAppLogger.Instance);

        var settings = store.Load();

        await Assert.That(settings.Scope).IsEqualTo(ScopeMode.VisibleInTable);
        await Assert.That(settings.GetCategory(Doors).Template).IsEqualTo(Doors.DefaultTemplate);
    }

    [Test]
    public async Task SaveAndLoad_RoundTripsAllValues()
    {
        using var directory = new TemporaryDirectory();
        var path = directory.File(Path.Combine("nested", "settings.json"));
        var store = new JsonFileSettingsStore(path, NullAppLogger.Instance);
        var settings = new NumberingSettings
        {
            LastCategoryKey = "doors",
            Scope = ScopeMode.SelectedInModel,
            ConflictPolicy = ConflictPolicyKind.WriteAnyway
        };
        settings.SetCategory("doors", new CategoryNumberingSettings("ДВ-{Уровень}.{N:00}", 5, OrderingKind.ColumnsLeftToRight, 750.5));

        store.Save(settings);
        store.Save(settings);
        var loaded = store.Load();

        await Assert.That(loaded.LastCategoryKey).IsEqualTo("doors");
        await Assert.That(loaded.Scope).IsEqualTo(ScopeMode.SelectedInModel);
        await Assert.That(loaded.ConflictPolicy).IsEqualTo(ConflictPolicyKind.WriteAnyway);
        await Assert.That(loaded.GetCategory(Doors)).IsEqualTo(settings.GetCategory(Doors));
        await Assert.That(File.Exists(path + ".tmp")).IsFalse();
    }

    [Test]
    public async Task Save_WritesReadableJson()
    {
        using var directory = new TemporaryDirectory();
        var path = directory.File("settings.json");
        var settings = new NumberingSettings();
        settings.SetCategory("doors", CategoryNumberingSettings.CreateDefault("Д-{N}"));

        new JsonFileSettingsStore(path, NullAppLogger.Instance).Save(settings);
        var json = File.ReadAllText(path);

        await Assert.That(json).Contains("\"schemaVersion\": 1");
        await Assert.That(json).Contains("\"ordering\": \"RowsTopToBottom\"");
        await Assert.That(json).Contains("\"template\": \"Д-{N}\"");
    }

    [Test]
    public async Task Load_BrokenFile_ReturnsDefaultsAndKeepsCopy()
    {
        using var directory = new TemporaryDirectory();
        var path = directory.File("settings.json");
        File.WriteAllText(path, "{ not a json");

        var settings = new JsonFileSettingsStore(path, NullAppLogger.Instance).Load();

        await Assert.That(settings.Categories.Count).IsEqualTo(0);
        await Assert.That(File.Exists(path)).IsFalse();
        await Assert.That(Directory.GetFiles(directory.Path, "settings.broken-*.json").Length).IsEqualTo(1);
    }

    [Test]
    public async Task Load_UnknownAndInvalidValues_FallBackToDefaults()
    {
        using var directory = new TemporaryDirectory();
        var path = directory.File("settings.json");
        File.WriteAllText(path, """
            {
              "schemaVersion": 99,
              "scope": "Everything",
              "conflictPolicy": "AskEveryTime",
              "futureOption": true,
              "categories": [
                { "key": "doors", "template": "Д-{N}", "startNumber": -4, "ordering": "Spiral", "toleranceMm": -10 },
                { "key": "", "template": "X-{N}" },
                { "key": "windows" }
              ]
            }
            """);

        var settings = new JsonFileSettingsStore(path, NullAppLogger.Instance).Load();
        var doors = settings.GetCategory(Doors);

        await Assert.That(settings.Scope).IsEqualTo(ScopeMode.VisibleInTable);
        await Assert.That(settings.ConflictPolicy).IsEqualTo(ConflictPolicyKind.SkipConflicting);
        await Assert.That(settings.Categories.Count).IsEqualTo(1);
        await Assert.That(doors.Template).IsEqualTo("Д-{N}");
        await Assert.That(doors.StartNumber).IsEqualTo(CategoryNumberingSettings.DefaultStartNumber);
        await Assert.That(doors.Ordering).IsEqualTo(OrderingKind.RowsTopToBottom);
        await Assert.That(doors.ToleranceMm).IsEqualTo(CategoryNumberingSettings.DefaultToleranceMm);
    }
}
