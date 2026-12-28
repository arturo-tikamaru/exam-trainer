namespace ExamTrainer.Study.Domain;

public static class StudyMachine
{
    public static StudyState Apply(StudyState state, StudyEvent happened, DateTimeOffset now) =>
        (state, happened) switch
        {
            (Reporting reporting, _) => TicketChat.Apply(reporting, happened, now),
            (Taking or Reviewing or StudyingCards, ReportOpened) => new WritingReport(state, now, null),
            (BrowsingTickets, TicketOpened e) => new WritingReport(e.Paused, now, e.Ticket),
            (Choosing or ChoosingCards, TicketsVisited) => new BrowsingTickets(),
            (Choosing or ChoosingCards, TaskOpened { State: Ready or StudyingCards } e) => e.State,
            (Choosing, RecordOpened e) => e.Review,
            (Choosing or BrowsingTickets, CardsVisited) => new ChoosingCards(),
            (ChoosingCards or BrowsingTickets, ExamsVisited) => new Choosing(),
            (Ready or Reviewing, Closed) => new Choosing(),
            (StudyingCards, Closed) => new ChoosingCards(),
            (Ready ready, ExamStarted) => ExamTaking.Start(ready, now),
            (Taking taking, _) => ExamTaking.Apply(taking, happened),
            (Grading grading, EssaysGraded e) => ExamTaking.Review(grading, e.Grades),
            (Grading grading, ClaudeFailed) => ExamTaking.Review(grading, []),
            (Choosing or ChoosingCards, DeckOpened { Cards.IsEmpty: false } e) => CardStudy.Open(e),
            (StudyingCards studying, _) => CardStudy.Apply(studying, happened),
            _ => state,
        };
}
