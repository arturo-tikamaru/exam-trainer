using System.Text.Json.Serialization.Metadata;
using ExamTrainer.Domain;

namespace ExamTrainer.Claude;

public sealed record ClaudeQuestion<T>(
    StudyState State,
    Subject Subject,
    string Prompt,
    string Schema,
    JsonTypeInfo<T> Output,
    string? PagesFolder = null
);

public sealed class ClaudeClient(AppSettings settings, ClaudeProcess process)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(10);

    public async Task<T> AskAsync<T>(ClaudeQuestion<T> question, CancellationToken cancellation)
    {
        var capability =
            ClaudeCapability.For(question.State)
            ?? throw new InvalidOperationException($"Claude is off in {question.State.GetType().Name}");
        Directory.CreateDirectory(settings.PastExamsOf(question.Subject));
        if (!Directory.Exists(settings.NotesOf(question.Subject)))
            throw new ClaudeException(FailureReason.NotesMissing, question.Subject.ToString(), "Copy the notes");
        return await process.AskAsync(
            new ClaudeCall<T>(
                question.State.GetType().Name,
                settings.ClaudePath,
                ClaudeArguments.Build(capability, question.Subject, question.Schema, settings, question.PagesFolder),
                settings.NotesOf(question.Subject),
                question.Prompt,
                question.Output,
                Timeout
            ),
            cancellation
        );
    }
}
