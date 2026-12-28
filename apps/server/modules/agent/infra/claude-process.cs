using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json.Serialization.Metadata;
using ExamTrainer.Agent.Application;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;

namespace ExamTrainer.Agent.Infra;

public sealed record ClaudeCall<T>(
    string Task,
    string Program,
    IReadOnlyList<string> Arguments,
    string Folder,
    string Prompt,
    JsonTypeInfo<T> Output,
    TimeSpan Timeout
);

public sealed class ClaudeProcess(ActivityLog log)
{
    public async Task<T> AskAsync<T>(ClaudeCall<T> call, CancellationToken cancellation)
    {
        var started = Stopwatch.GetTimestamp();
        var output = new ProcessOutput("", "");
        string? failure = null;
        using var timeout = new CancellationTokenSource(call.Timeout);
        using var either = CancellationTokenSource.CreateLinkedTokenSource(cancellation, timeout.Token);
        try
        {
            output = await ProcessRunner.RunAsync(
                call.Program,
                call.Arguments,
                call.Folder,
                call.Prompt,
                either.Token
            );
            return ClaudeAnswer.Parse(output, call.Output);
        }
        catch (Win32Exception error)
        {
            failure = $"{FailureReason.ClaudeMissing}: {error.Message}";
            throw new ClaudeException(FailureReason.ClaudeMissing, error.Message, "Install Claude Code");
        }
        catch (OperationCanceledException error)
        {
            output = (error as ProcessStoppedException)?.Partial ?? output;
            failure = timeout.IsCancellationRequested ? $"{FailureReason.TimedOut}" : "Canceled";
            if (!timeout.IsCancellationRequested)
                throw;
            throw new ClaudeException(FailureReason.TimedOut, "Claude took too long", "Try again");
        }
        catch (ClaudeException error)
        {
            failure = $"{error.Code}: {error.Message}\n{output.Complaints}".Trim();
            throw;
        }
        finally
        {
            var transcript = new Transcript(call.Task, call.Arguments, call.Prompt, output.Printed);
            log.KeepCall(call.Task, Stopwatch.GetElapsedTime(started), transcript, failure);
        }
    }
}
