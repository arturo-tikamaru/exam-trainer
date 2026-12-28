using System.Text.Json;
using ExamTrainer.Agent.Application;
using ExamTrainer.Agent.Infra;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Application;
using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class ActivityLogTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("log-").FullName;
    private readonly ActivityLog log;

    public ActivityLogTests() =>
        log = new(
            new AppSettings(folder, "obscura", "claude", 5318, new("https://example.com/")),
            TimeProvider.System
        );

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public async Task An_unexpected_failure_is_logged_and_ends_the_wait()
    {
        var happened = await JobGuard.RunAsync(
            () => throw new IOException("disk full"),
            log,
            CancellationToken.None
        );
        Assert.Equal(new ClaudeFailed(FailureReason.Unexpected), happened);
        var entry = Assert.Single(Entries());
        Assert.True(entry.IsError);
        Assert.Contains("disk full", entry.Detail);
    }

    [Theory]
    [InlineData("""echo '{"is_error":true,"result":"usage limit reached","type":"result"}'""", FailureReason.LimitReached)]
    [InlineData("echo 'no soy json'; echo 'algo ha fallado' >&2; exit 3", FailureReason.Unexpected)]
    public async Task A_failed_call_keeps_its_reason_and_its_output(string script, FailureReason reason)
    {
        if (OperatingSystem.IsWindows())
            return;
        var call = new ClaudeCall<Reply>(
            "Practicing", "/bin/sh", ["-c", script], folder, "", JsonContext.Default.Reply, TimeSpan.FromSeconds(10)
        );
        var failure = await Assert.ThrowsAsync<ClaudeException>(
            () => new ClaudeProcess(log).AskAsync(call, CancellationToken.None)
        );
        Assert.Equal(reason, failure.Code);
        var entry = Assert.Single(Entries());
        Assert.True(entry.IsError);
        Assert.Contains($"Practicing: {reason}", entry.Detail);
        Assert.NotEmpty(File.ReadAllText(Path.Combine(log.Folder, entry.Output!)));
    }

    [Fact]
    public async Task A_call_that_takes_too_long_keeps_what_it_had_done()
    {
        if (OperatingSystem.IsWindows())
            return;
        var script = """echo '{"type":"system","subtype":"init","claude_code_version":"9.9.9","model":"opus"}'; sleep 20""";
        var call = new ClaudeCall<Reply>(
            "Practicing", "/bin/sh", ["-c", script], folder, "¿Qué es f?", JsonContext.Default.Reply, TimeSpan.FromSeconds(1)
        );
        await Assert.ThrowsAsync<ClaudeException>(() => new ClaudeProcess(log).AskAsync(call, CancellationToken.None));
        var entry = Assert.Single(Entries());
        Assert.Contains("TimedOut", entry.Detail);
        Assert.Equal("9.9.9", entry.Call?.ClaudeVersion);
        Assert.Contains("¿Qué es f?", File.ReadAllText(Path.Combine(log.Folder, entry.Output!)));
    }

    [Fact]
    public async Task Many_tasks_can_write_at_the_same_time()
    {
        await Task.WhenAll(Enumerable.Range(0, 60).Select(n => Task.Run(() => log.Note("step", $"{n}"))));
        Assert.Equal(60, Entries().Select(entry => entry.Detail).Distinct().Count());
    }

    private IEnumerable<LogEntry> Entries() =>
        File.ReadLines(Assert.Single(Directory.GetFiles(log.Folder, "*.jsonl")))
            .Select(line => JsonSerializer.Deserialize(line, JsonContext.Default.LogEntry)!);
}
