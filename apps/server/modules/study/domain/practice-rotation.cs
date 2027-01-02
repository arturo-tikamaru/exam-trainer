using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed class PracticeRotation
{
    private readonly Practice practice;
    private readonly ILookup<string, double> shares;
    private readonly HashSet<string> recent;

    public PracticeRotation(
        Practice practice,
        IEnumerable<StudyRecord> newestFirst,
        IEnumerable<Question> prepared
    )
    {
        this.practice = practice;
        var exams = newestFirst.Select(record => SeenIn(record.Review)).Where(seen => seen.Count > 0).ToList();
        var waiting = prepared.Where(IsPractical).Select(question => question.Image!).ToList();
        shares = exams.SelectMany(seen => seen).ToLookup(seen => seen.Image, seen => seen.Share);
        recent = [.. waiting, .. exams.Take(1).SelectMany(seen => seen).Select(seen => seen.Image)];
    }

    public ImmutableArray<string> Pick(int count, bool isForMistakes)
    {
        string[][] kinds = [[.. practice.Diagrams.Keys], [.. practice.Sketches.Keys]];
        return isForMistakes
            ? [.. InOrder(kinds.SelectMany(images => images), RankForMistakes).Take(count)]
            :
            [
                .. kinds
                    .OrderBy(images => images.Sum(TimesUsed))
                    .SelectMany(images => InOrder(images, Rank).Index())
                    .OrderBy(image => image.Index)
                    .Select(image => image.Item)
                    .Take(count),
            ];
    }

    private IEnumerable<string> InOrder(IEnumerable<string> images, Func<string, int> rank) =>
        images
            .OrderBy(rank)
            .ThenBy(image => shares[image].FirstOrDefault())
            .ThenBy(image => image, StringComparer.Ordinal);

    private int TimesUsed(string image) => shares[image].Count() + (recent.Contains(image) && !shares.Contains(image) ? 1 : 0);

    private int Rank(string image) =>
        recent.Contains(image) ? 2
        : shares.Contains(image) ? 1
        : 0;

    private int RankForMistakes(string image) =>
        !shares.Contains(image) ? 1
        : shares[image].First() < 1 ? 0
        : 2;

    private static List<(string Image, double Share)> SeenIn(Reviewing review) =>
        [
            .. review
                .Exam.Questions.Zip(review.Result.Questions)
                .Where(pair => IsPractical(pair.First))
                .Select(pair => (pair.First.Image!, pair.Second.PictureShare)),
        ];

    private static bool IsPractical(Question question) =>
        question is EssayQuestion { Image: not null } essay && (essay.Sketch is not null || essay.Diagram is not null);
}
