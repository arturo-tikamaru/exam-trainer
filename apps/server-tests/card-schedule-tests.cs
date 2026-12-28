using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public class CardScheduleTests
{
    private static readonly TimeSpan Spain = TimeSpan.FromHours(1);
    private static readonly DateTimeOffset ExamDay = new(2027, 1, 12, 0, 0, 0, Spain);

    [Fact]
    public void Cards_wait_longer_each_time_and_start_over_after_a_miss()
    {
        var evening = At(2, 21);
        var once = CardStudy.Schedule(Samples.Card("a"), true, evening, ExamDay);
        var twice = CardStudy.Schedule(once, true, evening, ExamDay);
        var missed = CardStudy.Schedule(twice, false, evening, ExamDay);
        Assert.Equal(At(3), once.DueAt);
        Assert.Equal(At(5), twice.DueAt);
        Assert.Equal((0, At(2)), (missed.Streak, missed.DueAt));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(9)]
    public void Every_card_comes_back_for_the_final_review(int streak)
    {
        for (var day = 1; day < 10; day++)
        {
            var card = Samples.Card("a") with { Streak = streak };
            Assert.True(CardStudy.Schedule(card, true, At(day, 23), ExamDay).DueAt <= At(10));
        }
    }

    [Fact]
    public void A_card_known_in_the_final_review_does_not_come_back_the_same_day()
    {
        var card = CardStudy.Schedule(Samples.Card("a"), true, At(10, 9), ExamDay);
        Assert.Equal(At(11), card.DueAt);
    }

    [Fact]
    public void Exams_already_done_no_longer_hold_cards_back()
    {
        var card = Samples.Card("a") with { Streak = 5 };
        Assert.Equal(At(20), CardStudy.Schedule(card, true, At(13, 9), ExamDay).DueAt);
    }

    private static DateTimeOffset At(int day, int hour = 0) => new(2027, 1, day, hour, 0, 0, Spain);
}
