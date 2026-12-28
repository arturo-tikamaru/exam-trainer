using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public class UnsureTests
{
    private const int Precision = 6;

    private static StudyState Play(params StudyEvent[] events) =>
        events.Aggregate(
            StudyMachine.Apply(new Ready(Samples.Mock, Samples.Exam), new ExamStarted(), Samples.Now),
            (state, happened) => StudyMachine.Apply(state, happened, Samples.Now)
        );

    private static AnswerGiven Choose(string id, int option) => new(id, new(option, null));

    [Fact]
    public void The_review_tells_what_guessing_was_worth()
    {
        var review = Assert.IsType<Reviewing>(
            Play(
                Choose("c1", 1), new AnswerRated("c1", true),
                Choose("c2", 0), new AnswerRated("c2", true),
                Choose("c3", 3), new AnswerRated("c3", false),
                new ExamSubmitted()
            )
        );
        Assert.Equal((1, 1), (review.Guesses!.Correct, review.Guesses.Wrong));
        Assert.Equal(1.25 * 2 / 3, review.Guesses.Points, Precision);
    }

    [Fact]
    public void A_blank_question_is_never_unsure()
    {
        Assert.Null(Assert.IsType<Answering>(Play(new AnswerRated("c1", true))).Unsure);
        var cleared = Play(Choose("c1", 1), new AnswerRated("c1", true), new AnswerCleared("c1"));
        Assert.Empty(Assert.IsType<Answering>(cleared).Unsure!);
    }

    [Fact]
    public void A_doubt_can_be_taken_back()
    {
        var state = Play(Choose("c1", 1), new AnswerRated("c1", true), new AnswerRated("c1", false), new ExamSubmitted());
        Assert.Null(Assert.IsType<Reviewing>(state).Guesses);
    }
}
