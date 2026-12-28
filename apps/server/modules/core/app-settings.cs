namespace ExamTrainer.Core;

public sealed record AppSettings(
    string StudyFolder,
    string ObscuraPath,
    string ClaudePath,
    int Port,
    Uri UpdatesAddress
)
{
    private const int DefaultPort = 5318;

    public static AppSettings Load()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var folder = AppContext.BaseDirectory;
        var suffix = OperatingSystem.IsWindows() ? ".exe" : "";
        var ownClaude = Path.Combine(folder, "claude", $"claude{suffix}");
        var installedClaude = Path.Combine(home, ".local", "bin", $"claude{suffix}");
        return new(
            Path.GetFullPath(Read("STUDY_DIR") ?? Path.Combine(folder, "study-data")),
            Path.GetFullPath(
                Read("OBSCURA_PATH") ?? Path.Combine(folder, "browser", $"obscura{suffix}")
            ),
            Read("CLAUDE_PATH")
                ?? Array.Find([ownClaude, installedClaude], File.Exists)
                ?? "claude",
            int.TryParse(Read("STUDY_PORT"), out var port) ? port : DefaultPort,
            new(Read("UPDATES_URL") ?? "https://github.com/arturo-tikamaru/exam-trainer/releases/")
        );
    }

    private static string? Read(string name) => Environment.GetEnvironmentVariable(name);
}
