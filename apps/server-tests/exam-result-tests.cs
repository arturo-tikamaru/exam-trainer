using System.Collections.Immutable;
using ExamTrainer.Study.Domain;
using FsCheck.Xunit;
using Xunit;

namespace ExamTrainer.Tests;

public class ExamResultTests
{
    private const int Precision = 6;

    private static ImmutableDictionary<string, Answer> Choose(params int[] choices) =>
        choices
            .Select((choice, index) => ($"c{index + 1}", new Answer(choice, null)))
            .ToImmutableDictionary(pair => pair.Item1, pair => pair.Item2);

    [Fact]
    public void Three_wrong_answers_take_one_correct_away()
    {
        var result = ExamResult.Of(Samples.Exam, Choose(1, 0, 0, 1), []);
        Assert.Equal(0, result.Total, Precision);
        Assert.Equal(1.25, result.LostToPenalty, Precision);
    }

    [Fact]
    public void A_blank_answer_takes_nothing_away() =>
        Assert.Equal(1.25, ExamResult.Of(Samples.Exam, Choose(1), []).Total, Precision);

    [Fact]
    public void Each_key_point_counts_once_and_unknown_ones_never()
    {
        var answers = ImmutableDictionary<string, Answer>.Empty.Add("e1", new(null, "Texto"));
        var grade = new EssayGrade("e1", [0, 0, 1, 42, -1], "Bien");
        Assert.Equal(1, ExamResult.Of(Samples.Exam, answers, [grade]).Total, Precision);
    }

    [Property]
    public void The_mark_stays_between_zero_and_ten(byte a, byte b, byte c, byte d)
    {
        var result = ExamResult.Of(Samples.Exam, Choose(a % 4, b % 4, c % 4, d % 4), []);
        Assert.InRange(result.OutOfTen, 0, 10);
    }
}
