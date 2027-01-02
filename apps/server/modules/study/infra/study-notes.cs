using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class StudyNotes(AppSettings settings, ActivityLog log) : IStudyNotes
{
    private volatile Dictionary<Subject, SubjectNotes> library = ReadAll(settings);

    public void Reload() => library = ReadAll(settings);

    public ImmutableArray<Topic> TopicsOf(Subject subject) => library[subject].Topics;

    public ImmutableArray<NotePart> PartsOf(Subject subject, ImmutableArray<string>? chosen = null)
    {
        var parts = library[subject].Parts;
        return chosen is { } ids
            ? parts.RemoveAll(part => part.Topic is null || !ids.Contains(part.Topic))
            : parts;
    }

    public bool Verifies(
        Subject subject,
        Source source,
        string? image,
        ImmutableArray<string>? chosen = null
    )
    {
        var isVerified =
            Contains(subject, source.Quote, chosen) && (image is null || ImageOf(subject, image) is not null);
        if (!isVerified)
            log.Error("discarded", $"{subject}, {source.Section}, {image}, temas {(chosen is { } ids ? string.Join(' ', ids) : "todos")}: {source.Quote}");
        return isVerified;
    }

    public Practice PracticeOf(Subject subject) => library[subject].Practice;

    public string? ImageOf(Subject subject, string name) => library[subject].Images.GetValueOrDefault(name);

    public bool Contains(Subject subject, string quote, ImmutableArray<string>? chosen = null) =>
        Quotes.IsIn(
            chosen is null
                ? library[subject].Text
                : string.Concat(PartsOf(subject, chosen).Select(part => part.Simplified)),
            quote
        );

    private static Dictionary<Subject, SubjectNotes> ReadAll(AppSettings settings) =>
        Subjects.All.ToDictionary(subject => subject, subject => Read(settings.NotesOf(subject)));

    private static SubjectNotes Read(string folder)
    {
        var topics = NoteFiles.ReadTopics(folder);
        return new(
            NoteFiles.ImagesIn(folder),
            topics,
            NoteFiles.SplitAll(folder, topics),
            NoteFiles.ReadAll(folder),
            NoteFiles.ReadPractice(folder)
        );
    }

    private sealed record SubjectNotes(
        Dictionary<string, string> Images,
        ImmutableArray<Topic> Topics,
        ImmutableArray<NotePart> Parts,
        string Text,
        Practice Practice
    );
}
