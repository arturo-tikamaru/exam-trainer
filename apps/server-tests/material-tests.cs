using System.IO.Compression;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class MaterialTests : IDisposable
{
    private const string Diagrams =
        """{"coast.jpg":{"width":10,"height":10,"boxWidth":1,"boxHeight":1,"boxes":[{"id":"a","name":"Playa","accepts":[],"x":1,"y":1,"target":{"x":1,"y":1}}]}}""";

    private readonly string folder = Directory.CreateTempSubdirectory("material-tests-").FullName;
    private readonly StudyNotes notes;
    private readonly MaterialImport material;

    public MaterialTests()
    {
        var settings = new AppSettings(folder, "obscura", "claude", 5318, new("https://example.com/"));
        Directory.CreateDirectory(Path.Combine(folder, "notes", "coastal-planning"));
        File.WriteAllText(Path.Combine(folder, "notes", "coastal-planning", "apuntes.txt"), "antes");
        var log = new ActivityLog(settings, TimeProvider.System);
        notes = new(settings, log);
        material = new(settings, notes, log);
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public async Task New_material_is_used_without_restarting()
    {
        Assert.Equal(1, await AddAsync(("coastal-planning/diagrams.json", Diagrams)));
        Assert.Equal("Playa", notes.PracticeOf(Subject.CoastalPlanning).Diagrams["coast.jpg"].Boxes[0].Name);
        Assert.Equal("antes", Saved("apuntes.txt"));
    }

    [Theory]
    [InlineData("../session.json")]
    [InlineData("coastal-planning/../../session.json")]
    [InlineData("coastal-planning/images/program.exe")]
    [InlineData("other-subject/apuntes.txt")]
    [InlineData("/coastal-planning/apuntes.txt")]
    public async Task Nothing_changes_when_a_file_is_not_material(string stranger)
    {
        Assert.Null(await AddAsync(("coastal-planning/apuntes.txt", "nuevo"), (stranger, "{}")));
        Assert.Equal("antes", Saved("apuntes.txt"));
        Assert.False(File.Exists(Path.Combine(folder, "session.json")));
    }

    [Fact]
    public async Task Nothing_changes_when_the_solutions_are_damaged()
    {
        Assert.Null(await AddAsync(("coastal-planning/apuntes.txt", "nuevo"), ("coastal-planning/diagrams.json", "{")));
        Assert.Equal("antes", Saved("apuntes.txt"));
    }

    [Fact]
    public async Task A_file_that_is_not_a_zip_is_refused() =>
        Assert.Null(await material.AddAsync(new MemoryStream([1, 2, 3]), CancellationToken.None));

    private string Saved(string name) =>
        File.ReadAllText(Path.Combine(folder, "notes", "coastal-planning", name));

    private async Task<int?> AddAsync(params (string Name, string Text)[] files)
    {
        using var packed = new MemoryStream();
        using (var archive = new ZipArchive(packed, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var (name, text) in files)
            {
                await using var writer = new StreamWriter(archive.CreateEntry(name).Open());
                await writer.WriteAsync(text);
            }
        packed.Position = 0;
        return await material.AddAsync(packed, CancellationToken.None);
    }
}
