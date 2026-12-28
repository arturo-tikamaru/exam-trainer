using System.Text.Json.Serialization.Metadata;
using ExamTrainer.Agent.Application;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed record ClaudeQuestion<T>(
    StudyState State,
    Subject Subject,
    string Prompt,
    string Schema,
    JsonTypeInfo<T> Output
);

public sealed class StudyClaude(AppSettings settings, IClaude claude)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(10);

    public async Task<T> AskAsync<T>(
        ClaudeQuestion<T> question,
        CancellationToken cancellation,
        IReadPages? pages = null
    )
    {
        var task = question.State.GetType().Name;
        var capability =
            ClaudeCapability.For(question.State) ?? throw new InvalidOperationException($"Claude is off in {task}");
        var pastExams = Directory.CreateDirectory(settings.PastExamsOf(question.Subject)).FullName;
        var notes = settings.NotesOf(question.Subject);
        if (!Directory.Exists(notes))
            throw new ClaudeException(FailureReason.NotesMissing, question.Subject.ToString(), "Copy the notes");
        var extraFolder = capability.CanReadPastExams ? pastExams : null;
        var access =
            capability.CanReadWeb && pages is not null
                ? ClaudeAccess.ToFilesAndWeb(pages.Folder, extraFolder)
                : ClaudeAccess.ToFiles(extraFolder);
        return await claude.AskAsync(
            new ClaudeRequest<T>(
                task,
                ClaudeModel.Opus,
                Prompts.Rules,
                question.Prompt,
                question.Schema,
                question.Output,
                notes,
                access,
                Timeout
            ),
            cancellation
        );
    }

    public IReadPages OpenPages() => claude.OpenPages();
}
