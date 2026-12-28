namespace ExamTrainer.Domain;

public static class CardStudy
{
    private static readonly int[] DaysByStreak = [0, 1, 3, 7];

    public static StudyingCards Open(DeckOpened opened) =>
        new(opened.Subject, opened.Cards, false, 0);

    public static StudyState Apply(StudyingCards state, StudyEvent happened) =>
        happened switch
        {
            CardRevealed => state with { IsRevealed = true },
            CardGraded e when state.IsRevealed => Grade(state, e.IsKnown),
            _ => state,
        };

    public static Card Schedule(Card card, bool isKnown, DateTimeOffset now)
    {
        var streak = isKnown ? card.Streak + 1 : 0;
        var days = DaysByStreak[Math.Min(streak, DaysByStreak.Length - 1)];
        return card with { Streak = streak, DueAt = now.AddDays(days) };
    }

    private static StudyState Grade(StudyingCards state, bool isKnown)
    {
        var rest = state.Queue.RemoveAt(0);
        if (!isKnown)
            return state with { Queue = rest.Add(state.Queue[0]), IsRevealed = false };
        return rest.IsEmpty
            ? new ChoosingCards()
            : state with
            {
                Queue = rest,
                IsRevealed = false,
                Learned = state.Learned + 1,
            };
    }
}
