using System.Reflection;
using System.Text.Json;
using ExamTrainer.Claude;

namespace ExamTrainer.Logging;

public sealed record LogEntry(
    DateTimeOffset At,
    string Version,
    string Kind,
    bool IsError,
    string Detail,
    double? Seconds = null,
    string? Output = null,
    CallSummary? Call = null
);

public sealed class ActivityLog(AppSettings settings, TimeProvider clock)
{
    private const int MaxDetail = 4_000;
    private const int Attempts = 20;
    private static readonly TimeSpan Pause = TimeSpan.FromMilliseconds(10);
    private static readonly string Version =
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "";

    private readonly Lock gate = new();

    public string Folder { get; } = Path.Combine(settings.StudyFolder, "logs");

    public void Note(string kind, string detail) => Write(kind, false, detail);

    public void Error(string kind, string detail) => Write(kind, true, detail);

    public void KeepCall(string task, TimeSpan duration, Transcript transcript, string? error)
    {
        var file = $"claude/{clock.GetLocalNow():yyyy-MM-dd-HHmmss-fff}-{task}.jsonl";
        Append(file, transcript.Text);
        var seconds = Math.Round(duration.TotalSeconds, 1);
        Write("claude", error is not null, error is null ? task : $"{task}: {error}", seconds, file, transcript.Summary);
    }

    private void Write(string kind, bool isError, string detail, double? seconds = null, string? output = null, CallSummary? call = null)
    {
        var now = clock.GetLocalNow();
        var shortened = detail.Length > MaxDetail ? detail[..MaxDetail] : detail;
        var entry = new LogEntry(now, Version, kind, isError, shortened, seconds, output, call);
        Append($"{now:yyyy-MM-dd}.jsonl", JsonSerializer.Serialize(entry, JsonContext.Default.LogEntry) + "\n");
    }

    private void Append(string name, string text)
    {
        var path = Path.Combine(Folder, name);
        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? Folder);
                lock (gate)
                    File.AppendAllText(path, text);
                return;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                Thread.Sleep(Pause);
            }
        }
    }
}
