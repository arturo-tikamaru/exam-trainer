using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<Outcome>))]
public enum Outcome
{
    [JsonStringEnumMemberName("correct")] Correct,
    [JsonStringEnumMemberName("wrong")] Wrong,
    [JsonStringEnumMemberName("blank")] Blank,
    [JsonStringEnumMemberName("graded")] Graded,
}

public sealed record QuestionResult(string QuestionId, Outcome Outcome, double Points)
{
    public ImmutableArray<ZoneResult> Zones { get; init; } = [];
    public ImmutableArray<BoxResult> Boxes { get; init; } = [];

    [JsonIgnore]
    public double PictureShare => PicturePoints / Math.Max(1, Zones.Length + Boxes.Length);

    private double PicturePoints => Zones.Sum(zone => zone.Share) + Boxes.Count(box => box.IsRight);
}

public sealed record ExamResult(
    ImmutableArray<QuestionResult> Questions,
    double LostToPenalty,
    double Total,
    double Maximum
)
{
    public double OutOfTen => Maximum == 0 ? 0 : Total / Maximum * 10;

    public static ExamResult Of(
        Exam exam,
        ImmutableDictionary<string, Answer> answers,
        ImmutableArray<EssayGrade> grades
    )
    {
        var choices = exam.Questions.OfType<ChoiceQuestion>().ToList();
        var pointsPerChoice = choices.Count == 0 ? 0 : exam.ChoicePoints / choices.Count;
        var results = exam
            .Questions.Select(question =>
                question switch
                {
                    ChoiceQuestion choice => Grade(choice, answers, pointsPerChoice),
                    EssayQuestion essay => Grade(essay, answers, grades),
                    _ => throw new InvalidOperationException("Unknown question"),
                }
            )
            .ToImmutableArray();
        var wrong = results.Count(result => result.Outcome == Outcome.Wrong);
        var lost = wrong * exam.WrongAnswerPenalty * pointsPerChoice;
        var earned = results.Where(r => r.Outcome != Outcome.Graded).Sum(r => r.Points);
        var essays = results.Where(r => r.Outcome == Outcome.Graded).Sum(r => r.Points);
        var essayMaximum = exam.Questions.OfType<EssayQuestion>().Sum(essay => essay.Points);
        var choiceMaximum = choices.Count == 0 ? 0 : exam.ChoicePoints;
        return new(results, lost, Math.Max(0, earned - lost) + essays, choiceMaximum + essayMaximum);
    }

    private static QuestionResult Grade(
        ChoiceQuestion question,
        ImmutableDictionary<string, Answer> answers,
        double points
    )
    {
        if (!answers.TryGetValue(question.Id, out var answer))
            return new(question.Id, Outcome.Blank, 0);
        return answer.Choice == question.CorrectIndex
            ? new(question.Id, Outcome.Correct, points)
            : new(question.Id, Outcome.Wrong, 0);
    }

    private static QuestionResult Grade(
        EssayQuestion question,
        ImmutableDictionary<string, Answer> answers,
        ImmutableArray<EssayGrade> grades
    )
    {
        var answer = answers.GetValueOrDefault(question.Id);
        ImmutableArray<ZoneResult> zones = question.Sketch is { } sketch
            ? SketchGrader.Grade(sketch, answer?.Marks)
            : [];
        ImmutableArray<BoxResult> boxes = question.Diagram is { } diagram
            ? DiagramGrader.Grade(diagram, answer?.Labels)
            : [];
        if (answer is null)
            return new(question.Id, Outcome.Blank, 0) { Zones = zones, Boxes = boxes };
        var covered = grades
            .Where(grade => grade.QuestionId == question.Id)
            .SelectMany(grade => grade.CoveredKeyPoints)
            .Where(index => index >= 0 && index < question.KeyPoints.Length)
            .Distinct()
            .Count();
        var earned = covered + zones.Sum(zone => zone.Share) + boxes.Count(box => box.IsRight);
        var share = earned / (question.KeyPoints.Length + zones.Length + boxes.Length);
        return new(question.Id, Outcome.Graded, share * question.Points) { Zones = zones, Boxes = boxes };
    }
}
