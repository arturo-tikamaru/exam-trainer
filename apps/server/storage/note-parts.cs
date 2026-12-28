using System.Collections.Immutable;
using System.Text;
using ExamTrainer.Domain;

namespace ExamTrainer.Storage;

public sealed record NotePart(string Document, string Text, string? Topic = null)
{
    public string Simplified { get; } = StudyNotes.Simplify(Text);
}

public static class NoteParts
{
    public const int TargetLength = 12_000;

    public static ImmutableArray<NotePart> Split(string document, string text, params IReadOnlyList<Topic> topics)
    {
        var starts = StartsIn(document, topics);
        var parts = ImmutableArray.CreateBuilder<NotePart>();
        var current = new StringBuilder();
        var topic = starts.GetValueOrDefault("");
        void Close()
        {
            if (!string.IsNullOrWhiteSpace(current.ToString()))
                parts.Add(new(document, current.ToString(), topic));
            current.Clear();
        }
        foreach (var line in text.Split('\n'))
        {
            var isStart = starts.Remove(line.Trim(), out var next);
            if (isStart || (current.Length > 0 && current.Length + line.Length > TargetLength))
                Close();
            if (isStart)
                topic = next;
            current.Append(line).Append('\n');
        }
        Close();
        return parts.ToImmutable();
    }

    public static ImmutableArray<NotePart> LeastUsed(
        IEnumerable<NotePart> parts,
        IReadOnlyCollection<string> usedQuotes,
        int letters
    )
    {
        var taken = 0;
        return
        [
            .. parts
                .OrderBy(part => usedQuotes.Count(quote => StudyNotes.HasQuote(part.Simplified, quote)))
                .ThenBy(_ => Random.Shared.Next())
                .TakeWhile(part => (taken += part.Text.Length) - part.Text.Length < letters),
        ];
    }

    private static Dictionary<string, string> StartsIn(string document, IReadOnlyList<Topic> topics) =>
        topics
            .SelectMany(topic => topic.Starts.Select(start => (topic.Id, start)))
            .Where(entry => entry.start.File == document)
            .ToDictionary(entry => entry.start.Line ?? "", entry => entry.Id);
}
