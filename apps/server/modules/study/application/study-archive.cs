using System.Collections.Immutable;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Application;

public sealed class StudyArchive(
    IRecordStore records,
    IDeckStore decks,
    ITicketStore tickets,
    IOpinionStore opinions,
    ActivityLog log,
    TimeProvider clock
)
{
    private StudyRecord? record;

    public SessionView Show(
        StudyState state,
        ImmutableArray<Doubt> doubts,
        IReadOnlyList<TaskSummary> tasks,
        IReadOnlyList<TopicChoice> topics,
        Today? today
    ) =>
        new(state, doubts, records.Summaries, decks.Summaries, tickets.All, tasks, topics, opinions.NewestFirst, today);

    public StudyRecord? Open(string id) => records.Find(id) is { } found ? record = found : null;

    public TicketOpened? OpenTicket(string id)
    {
        if (tickets.Find(id) is not { } ticket)
            return null;
        if (records.FindByQuestion(ticket.TargetId) is { } found)
            return new((record = found).Review, ticket);
        return decks.Find(ticket.Subject, ticket.TargetId) is { } card
            ? new(new StudyingCards(ticket.Subject, [card], true, 0), ticket)
            : null;
    }

    public StudyState Refresh(StudyState prepared) =>
        prepared is StudyingCards cards
            ? cards with { Queue = cards.Queue.ConvertAll(card => decks.Find(cards.Subject, card.Id) ?? card) }
            : prepared;

    public void CloseTicket(string id)
    {
        if (tickets.Find(id) is { ClosedAt: null } ticket)
            tickets.Save(ticket with { ClosedAt = clock.GetUtcNow() });
    }

    public void Judge(QuestionJudged judged)
    {
        if (records.FindByQuestion(judged.QuestionId) is { } found
            && QuestionOpinion.From(judged, found.Review.Exam, clock.GetUtcNow()) is { } opinion)
            opinions.Save(opinion);
        else
            opinions.Forget(judged.QuestionId);
    }

    public void Keep(StudyState before, StudyEvent happened, StudyState after)
    {
        if (before.GetType() != after.GetType())
            log.Note("step", $"{before.GetType().Name} > {after.GetType().Name} {(after as Failed)?.Reason}".Trim());
        if (before is StudyingCards { IsRevealed: true } cards && happened is CardGraded graded)
            decks.Grade(cards.Subject, cards.Queue[0].Id, graded.IsKnown);
        if (before is CheckingReport checking && happened is ReportChecked { Verdict.Card: { } card })
            decks.Replace(checking.Ticket.Subject, card);
        if (after is Reporting { Ticket: { } ticket })
            tickets.Save(ticket);
        if (before is Reporting { Ticket: { } closed } && happened is ReportClosed)
            CloseTicket(closed.Id);
    }

    public void Keep(StudyState state, ImmutableArray<Doubt> doubts)
    {
        if (state is Choosing or Ready)
            record = null;
        if ((state as Reviewing ?? (state as Reporting)?.Paused) is not Reviewing review)
            return;
        var now = clock.GetUtcNow();
        record ??= new(now.ToString("yyyy-MM-dd-HHmmss-fff", null), now, review, doubts);
        records.Save(record = record with { Review = review, Doubts = doubts });
    }
}
