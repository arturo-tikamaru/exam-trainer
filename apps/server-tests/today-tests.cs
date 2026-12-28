using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public class TodayTests
{
    [Fact]
    public void The_weakest_topic_needs_more_than_one_question()
    {
        TopicMark[] marks = [new("1", 0), new("1", 0.5), new("2", 1), new("2", 0.4), new("3", 1)];
        Assert.Equal("2", TopicMarks.WeakestOf(marks));
        Assert.Null(TopicMarks.WeakestOf([new("1", 0), new("1", 0), new("3", 1)]));
    }

    [Fact]
    public void Old_failures_are_forgotten_once_the_topic_goes_well()
    {
        var marks = Enumerable.Repeat(new TopicMark("1", 0), 6).Concat(Enumerable.Repeat(new TopicMark("1", 1), 20));
        Assert.Null(TopicMarks.WeakestOf(marks));
    }

    [Fact]
    public void A_right_answer_given_with_doubts_counts_as_half_lost()
    {
        var review = new Reviewing(Samples.Exam, Samples.NoAnswers.Add("c1", new(1, null)), ExamMode.Mock, []) { Unsure = ["c1"] };
        Assert.Equal([0.5, 1, 1, 1, 1], TopicMarks.Of(review, _ => "1").Select(mark => mark.Lost));
        Assert.Empty(TopicMarks.Of(review with { Answers = Samples.NoAnswers }, _ => "1"));
    }

    [Fact]
    public void An_exam_is_over_the_day_after_in_Spain()
    {
        Assert.False(Subjects.IsOver(Subject.CoastalPlanning, new(2027, 1, 7, 22, 59, 0, TimeSpan.Zero)));
        Assert.True(Subjects.IsOver(Subject.CoastalPlanning, new(2027, 1, 7, 23, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void A_suggested_topic_never_leaves_what_she_has_studied()
    {
        var asked = new ExamRequested(Samples.Mock with { Topics = ["2"] });
        var started = Assert.IsType<Generating>(TaskMachine.Start(new Choosing(), asked, _ => null));
        Assert.Equal(["2"], started.Request.Topics!.Value);
        Assert.Null(TaskMachine.Start(new Choosing(), asked, _ => ["1"]));
    }
}
