using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace ExamTrainer.Study.Domain;

public static class DiagramGrader
{
    private const int LettersPerTypo = 6;
    private const int MaxTypos = 2;
    private static readonly string[] Articles = ["el", "la", "los", "las"];

    public static ImmutableArray<BoxResult> Grade(
        Diagram diagram,
        ImmutableDictionary<string, string>? labels
    ) =>
        [
            .. diagram.Boxes.Select(box => new BoxResult(
                box.Id,
                IsRight(diagram, box, Simplify(labels?.GetValueOrDefault(box.Id) ?? ""))
            )),
        ];

    private static bool IsRight(Diagram diagram, Box box, string written)
    {
        var typos = TyposIn(box, written);
        var closest = diagram.Boxes.Min(other => TyposIn(other, written));
        return typos <= Math.Min(MaxTypos, written.Length / LettersPerTypo) && typos == closest;
    }

    private static int TyposIn(Box box, string written) =>
        box.Accepts.Prepend(box.Name).Min(name => Distance(Simplify(name), written));

    private static string Simplify(string text)
    {
        var letters = text.ToLowerInvariant()
            .Normalize(NormalizationForm.FormD)
            .Where(letter => CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark)
            .Select(letter => char.IsLetterOrDigit(letter) ? letter : ' ');
        var words = string.Concat(letters).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words.Length > 1 && Articles.Contains(words[0]) ? words.Skip(1) : words);
    }

    private static int Distance(string one, string other)
    {
        var previous = Enumerable.Range(0, other.Length + 1).ToArray();
        foreach (var (row, letter) in one.Index())
        {
            var current = new int[other.Length + 1];
            current[0] = row + 1;
            for (var column = 1; column <= other.Length; column++)
                current[column] = Math.Min(
                    Math.Min(previous[column], current[column - 1]) + 1,
                    previous[column - 1] + (letter == other[column - 1] ? 0 : 1)
                );
            previous = current;
        }
        return previous[^1];
    }
}
