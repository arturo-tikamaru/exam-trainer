using System.Collections.Immutable;
using System.Text;
using ExamTrainer.Domain;
using ExamTrainer.Logging;

namespace ExamTrainer.Storage;

public sealed class StudyNotes(AppSettings settings, ActivityLog log)
{
    private const int MinimumLetters = 20;
    private const string Accented = "áàâäéèêëíìîïóòôöúùûüñç";
    private const string Plain = "aaaaeeeeiiiioooouuuunc";
    private readonly Dictionary<Subject, Dictionary<string, string>> images = Subjects.All.ToDictionary(
        subject => subject,
        subject => NoteFiles.ImagesIn(settings.NotesOf(subject))
    );
    private readonly Dictionary<Subject, ImmutableArray<Topic>> topics = Subjects.All.ToDictionary(
        subject => subject,
        subject => NoteFiles.ReadTopics(settings.NotesOf(subject))
    );
    private readonly Dictionary<Subject, ImmutableArray<NotePart>> parts = Subjects.All.ToDictionary(
        subject => subject,
        subject => NoteFiles.SplitAll(settings.NotesOf(subject), NoteFiles.ReadTopics(settings.NotesOf(subject)))
    );
    private readonly Dictionary<Subject, string> texts = Subjects.All.ToDictionary(
        subject => subject,
        subject => NoteFiles.ReadAll(settings.NotesOf(subject))
    );

    public ImmutableArray<Topic> TopicsOf(Subject subject) => topics[subject];

    public ImmutableArray<NotePart> PartsOf(Subject subject, ImmutableArray<string>? chosen = null) =>
        chosen is { } ids
            ? parts[subject].RemoveAll(part => part.Topic is null || !ids.Contains(part.Topic))
            : parts[subject];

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

    public string? ImageOf(Subject subject, string name) => images[subject].GetValueOrDefault(name);

    public bool Contains(Subject subject, string quote, ImmutableArray<string>? chosen = null) =>
        HasQuote(
            chosen is null
                ? texts[subject]
                : string.Concat(PartsOf(subject, chosen).Select(part => part.Simplified)),
            quote
        );

    public static bool HasQuote(string simplifiedText, string quote)
    {
        var letters = Simplify(quote);
        return letters.Length >= MinimumLetters
            && simplifiedText.Contains(letters, StringComparison.Ordinal);
    }

    public static string Simplify(string text)
    {
        var letters = new StringBuilder(text.Length);
        foreach (var character in text.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant))
        {
            var accent = Accented.IndexOf(character, StringComparison.Ordinal);
            letters.Append(accent < 0 ? character : Plain[accent]);
        }
        return letters.ToString();
    }
}
