using System.Diagnostics;
using System.IO.Compression;
using ExamTrainer.Updates.Domain;

namespace ExamTrainer.Updates.Infra;

public sealed class ProgramInstaller : IProgramInstaller
{
    public const string RestartCommand = "after-update";

    private static string Program =>
        Environment.ProcessPath ?? throw new IOException("The path of the program is unknown");

    public void Replace(byte[] package)
    {
        var (program, draft) = (Program, $"{Program}.new");
        using (var unpacked = new GZipStream(new MemoryStream(package), CompressionMode.Decompress))
        using (var file = File.Create(draft))
            unpacked.CopyTo(file);
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(draft, File.GetUnixFileMode(program));
        File.Move(program, $"{program}.old", overwrite: true);
        File.Move(draft, program);
    }

    public void Restart() =>
        Process.Start(new ProcessStartInfo(Program, RestartCommand) { UseShellExecute = false });
}
