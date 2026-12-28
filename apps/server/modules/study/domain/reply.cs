using System.Collections.Immutable;
using ExamTrainer.Core;

namespace ExamTrainer.Study.Domain;

public sealed record Reply(ImmutableArray<string> Paragraphs, ImmutableArray<Source> Sources)
{
    public const string NothingConfirmed = "No he encontrado en internet una página que lo confirme.";

    public ImmutableArray<WebFinding> Web
    {
        get => field.IsDefault ? [] : field;
        init;
    }

    public static Reply Plain(string text) => new([text], []);

    public Reply Checked(Func<Source, bool> isInNotes, Func<WebFinding, WebFinding?> confirm)
    {
        ImmutableArray<WebFinding> confirmed = [.. Web.Select(confirm).OfType<WebFinding>()];
        var hasLostAll = !Web.IsEmpty && confirmed.IsEmpty;
        return new(hasLostAll ? [.. Paragraphs, NothingConfirmed] : Paragraphs, [.. Sources.Where(isInNotes)])
        {
            Web = confirmed,
        };
    }
}

public sealed record Doubt(int Number, string Text, Reply Reply);
