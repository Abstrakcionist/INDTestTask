using INDModule.Core.Diagnostics;

namespace INDModule.Core.Tests.Diagnostics;

public sealed class FileAppLoggerTests
{
    [Test]
    public async Task Error_WritesMessageAndExceptionDetails()
    {
        using var directory = new TemporaryDirectory();
        var logger = new FileAppLogger(directory.Path);

        logger.Error("Не удалось применить номера", new InvalidOperationException("boom"));
        var content = File.ReadAllText(logger.CurrentFilePath);

        await Assert.That(content).Contains("[ERROR]");
        await Assert.That(content).Contains("Не удалось применить номера");
        await Assert.That(content).Contains("System.InvalidOperationException: boom");
    }

    [Test]
    public async Task Constructor_RemovesOutdatedLogs()
    {
        using var directory = new TemporaryDirectory();
        var outdated = directory.File("numbering-20000101.log");
        File.WriteAllText(outdated, "old");
        File.SetLastWriteTime(outdated, DateTime.Now.AddDays(-30));

        _ = new FileAppLogger(directory.Path, 14);

        await Assert.That(File.Exists(outdated)).IsFalse();
    }

    [Test]
    public async Task Write_ConcurrentCalls_KeepEveryLine()
    {
        using var directory = new TemporaryDirectory();
        var logger = new FileAppLogger(directory.Path);

        Parallel.For(0, 200, index => logger.Info($"line {index}"));
        var lines = File.ReadAllLines(logger.CurrentFilePath);

        await Assert.That(lines.Length).IsEqualTo(200);
    }
}
