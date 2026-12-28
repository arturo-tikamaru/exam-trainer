using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public class PracticalExamTests
{
    private static readonly ExamRequest Request = new(Subject.CoastalPlanning, ExamFormat.Full, ExamMode.Mock);

    [Fact]
    public void Spare_questions_never_push_the_practical_ones_out()
    {
        var exam = new ExamDraft([], [.. Theory(5), .. Practical(2)]).ToExam(Request, (_, _) => true)!;
        Assert.Equal(6, exam.Questions.Length);
        Assert.Equal([false, false, false, false, true, true], exam.Questions.Select(question => question.Image is not null));
    }

    [Fact]
    public void Too_few_theory_questions_are_not_an_exam() =>
        Assert.Null(new ExamDraft([], [.. Theory(3), .. Practical(4)]).ToExam(Request, (_, _) => true));

    private static IEnumerable<EssayDraft> Theory(int count) => Enumerable.Range(1, count).Select(_ => Draft(null));

    private static IEnumerable<EssayDraft> Practical(int count) => Enumerable.Range(1, count).Select(_ => Draft("photo.jpg"));

    private static EssayDraft Draft(string? image) =>
        new("Explica", [.. Enumerable.Range(1, 5).Select(number => new KeyPointDraft($"Punto {number}", "cita"))], Samples.Notes, image);
}
