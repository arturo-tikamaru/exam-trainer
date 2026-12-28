using ExamTrainer.Domain;
using FsCheck.Xunit;
using Xunit;

namespace ExamTrainer.Tests;

public class StudyMachineTests
{
    private static readonly StudyEvent Essay = new AnswerGiven("e1", new(null, "Bradicardia"));

    [Fact]
    public void The_clock_starts_with_the_exam()
    {
        var state = Samples.Run(new TaskOpened(new Ready(Samples.Mock, Samples.Exam)), new ExamStarted());
        Assert.Equal(Samples.Now.AddMinutes(25), Assert.IsType<Answering>(state).EndsAt);
    }

    [Fact]
    public void Practice_has_help_and_no_clock()
    {
        var state = Samples.Run(new TaskOpened(new Ready(Samples.Practice, Samples.Exam)), new ExamStarted());
        Assert.IsType<Practicing>(state);
        Assert.False(Assert.IsType<ClaudeCapability>(ClaudeCapability.For(state)).CanReadPastExams);
    }

    [Fact]
    public void Claude_grades_only_answered_essays()
    {
        StudyEvent[] start = [new TaskOpened(new Ready(Samples.Mock, Samples.Exam)), new ExamStarted()];
        Assert.IsType<Reviewing>(Samples.Run([.. start, new ExamSubmitted()]));
        Assert.IsType<Grading>(Samples.Run([.. start, Essay, new ExamSubmitted()]));
    }

    [Fact]
    public void A_missed_card_comes_back_at_the_end()
    {
        var state = Samples.Run(
            new CardsVisited(),
            new DeckOpened(Subject.CetaceanBiology, [Samples.Card("a"), Samples.Card("b")]),
            new CardRevealed(),
            new CardGraded(false)
        );
        var ids = Assert.IsType<StudyingCards>(state).Queue.Select(card => card.Id);
        Assert.Equal(["b", "a"], ids);
    }

    [Property(MaxTest = 2000)]
    public void Any_sequence_keeps_the_rules(byte[] choices)
    {
        var state = Samples.Run(choices.Select(choice => Samples.Events[choice % Samples.Events.Length]));
        var capability = ClaudeCapability.For(state);
        if (state is Answering or Ready or Choosing or StudyingCards or WritingReport)
            Assert.Null(capability);
        if (capability?.Tools.Contains("WebSearch") == true)
            Assert.IsType<Reviewing>(state);
        if (state is Taking taking)
        {
            Assert.InRange(taking.Position, 0, taking.Exam.Questions.Length - 1);
            Assert.DoesNotContain("unknown", taking.Answers.Keys);
        }
        Assert.False(state is Reporting { Paused: Reporting });
        if (state is StudyingCards cards)
            Assert.NotEmpty(cards.Queue);
    }

    [Fact]
    public void Cards_wait_longer_each_time_and_start_over_after_a_miss()
    {
        var once = CardStudy.Schedule(Samples.Card("a"), true, Samples.Now);
        var twice = CardStudy.Schedule(once, true, Samples.Now);
        var missed = CardStudy.Schedule(twice, false, Samples.Now);
        Assert.Equal(Samples.Now.AddDays(1), once.DueAt);
        Assert.Equal(Samples.Now.AddDays(3), twice.DueAt);
        Assert.Equal((0, Samples.Now), (missed.Streak, missed.DueAt));
    }
}
