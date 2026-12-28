using System.Diagnostics;
using System.IO.Compression;

namespace ExamTrainer.Core.Logging;

public sealed record PackageView(string Name, long Bytes);

public static class LogPackage
{
    private static readonly string[] Folders = ["logs", "tickets", "past-exams", "flashcards"];

    public static PackageView Create(string studyFolder, string target, DateTimeOffset now)
    {
        var name = $"Estudiar - registros {now:yyyy-MM-dd HH-mm-ss}.zip";
        var path = Path.Combine(target, name);
        var anonymous = new Anonymous(Environment.UserName);
        using (var package = ZipFile.Open(path, ZipArchiveMode.Create))
        {
            foreach (var file in Folders.SelectMany(folder => FilesIn(Path.Combine(studyFolder, folder))))
            {
                var entryName = Path.GetRelativePath(studyFolder, file).Replace('\\', '/');
                var isConversation = entryName.StartsWith("logs/claude/", StringComparison.Ordinal);
                using var source = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(source);
                using var copy = new StreamWriter(package.CreateEntry(entryName).Open());
                var text = reader.ReadToEnd();
                copy.Write(isConversation ? anonymous.CleanConversation(text) : anonymous.CleanText(text));
            }
        }
        return new(name, new FileInfo(path).Length);
    }

    public static void Reveal(string path)
    {
        if (OperatingSystem.IsWindows())
            Process.Start("explorer.exe", $"/select,\"{path}\"");
    }

    private static IEnumerable<string> FilesIn(string folder) =>
        Directory.Exists(folder)
            ? Directory.EnumerateFiles(folder, "*.json*", SearchOption.AllDirectories)
            : [];
}
