using System.IO.Compression;
using ExamTrainer.Core.Logging;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class LogPackageTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("package-").FullName;

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public void The_package_carries_logs_and_tickets_and_nothing_else()
    {
        foreach (var name in new[] { "logs/a.jsonl", "logs/claude/a.jsonl", "tickets/a.json", "notes/apuntes.txt", "past-exams/b.json", "session.json" })
        {
            var path = Path.Combine(folder, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "{}");
        }
        var target = Directory.CreateDirectory(Path.Combine(folder, "desktop")).FullName;
        var made = LogPackage.Create(folder, target, DateTimeOffset.Now);
        using var package = ZipFile.OpenRead(Path.Combine(target, made.Name));
        var names = package.Entries.Select(entry => entry.FullName).ToList();
        Assert.Equal(4, names.Count);
        Assert.All(names, name => Assert.Matches("^(logs|tickets|past-exams)/", name));
    }
}
