using System.Collections.Immutable;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed record KeyPointDraft(string Text, string Quote);

public sealed record EssayDraft(
    string Prompt,
    ImmutableArray<KeyPointDraft> KeyPoints,
    Source Source,
    string? Image = null
)
{
    private const int MinimumKeyPoints = 3;

    public EssayDraft? Confirm(Func<Source, string?, bool> isVerified)
    {
        var confirmed = KeyPoints
            .Where(point => isVerified(Source with { Quote = point.Quote }, null))
            .ToImmutableArray();
        return confirmed.Length >= MinimumKeyPoints && isVerified(Source, Image)
            ? this with { KeyPoints = confirmed }
            : null;
    }

    public EssayQuestion ToQuestion(string id, double points) =>
        new EssayQuestion(id, Prompt, Source, points, [.. KeyPoints.Select(point => point.Text)])
        {
            Image = Image,
        };
}
