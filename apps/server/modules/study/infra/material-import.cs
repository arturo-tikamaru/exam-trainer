using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed partial class MaterialImport(AppSettings settings, IStudyNotes notes, ActivityLog log) : IMaterialImport
{
    private const long MaxBytes = 200_000_000;

    public async Task<int?> AddAsync(Stream zip, CancellationToken cancellation)
    {
        var staging = Directory.CreateTempSubdirectory("material-").FullName;
        try
        {
            var packed = Path.Combine(staging, "material.zip");
            await using (var file = File.Create(packed))
                await zip.CopyToAsync(file, cancellation);
            var names = Extract(packed, staging);
            foreach (var name in names)
                Replace(Path.Combine(staging, name), Path.Combine(settings.StudyFolder, "notes", name));
            notes.Reload();
            log.Note("material", $"{names.Count} files");
            return names.Count;
        }
        catch (Exception error) when (error is InvalidDataException or JsonException or IOException)
        {
            log.Error("material", error.Message);
            return null;
        }
        finally
        {
            Directory.Delete(staging, recursive: true);
        }
    }

    private static List<string> Extract(string packed, string staging)
    {
        using var archive = ZipFile.OpenRead(packed);
        var files = archive.Entries.Where(entry => entry.Name.Length > 0).ToList();
        if (files.Count == 0 || files.Sum(file => file.Length) > MaxBytes)
            throw new InvalidDataException("The file is empty or too big");
        if (files.Find(file => !IsMaterial(file.FullName)) is { } stranger)
            throw new InvalidDataException($"Not study material: {stranger.FullName}");
        foreach (var file in files)
        {
            var path = Path.Combine(staging, file.FullName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            file.ExtractToFile(path);
        }
        foreach (var subject in Subjects.All)
        {
            NoteFiles.ReadTopics(Path.Combine(staging, Subjects.FolderOf(subject)));
            NoteFiles.ReadPractice(Path.Combine(staging, Subjects.FolderOf(subject)));
        }
        return [.. files.Select(file => file.FullName)];
    }

    private static void Replace(string from, string to)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        File.Copy(from, to, overwrite: true);
    }

    private static bool IsMaterial(string name) =>
        MaterialName().Match(name) is { Success: true } match
        && Subjects.All.Any(subject => Subjects.FolderOf(subject) == match.Groups["subject"].Value);

    [GeneratedRegex(@"\A(?<subject>[a-z-]+)/(images/[a-z0-9-]+\.(jpg|md)|[a-z0-9-]+\.(txt|md|json))\z")]
    private static partial Regex MaterialName();
}
