namespace ExamTrainer.Study.Domain;

public static class TicketChat
{
    private const int MaxCharacters = 2_000;
    private const string Apology =
        "No he podido comprobarlo. Escríbeme otra vez, con más detalle, y lo vuelvo a mirar.";

    public static StudyState Apply(Reporting state, StudyEvent happened, DateTimeOffset now) =>
        (state, happened) switch
        {
            (_, ReportLeft or ReportClosed) => Resume(state, now),
            (WritingReport s, ReportSent { Text.Length: > 0 and <= MaxCharacters } e) => Send(s, e, now),
            (CheckingReport s, ReportChecked { Verdict: { } verdict }) => Answer(s, verdict),
            (CheckingReport s, ReportChecked) when s.Attempt < TaskMachine.MaxAttempts => s with
            {
                Attempt = s.Attempt + 1,
            },
            (CheckingReport s, ReportChecked or ClaudeFailed) => Answer(
                s,
                new(ReportOutcome.Asking, Apology)
            ),
            _ => state,
        };

    private static StudyState Resume(Reporting state, DateTimeOffset now) =>
        state.Paused is Answering answering
            ? answering with
            {
                EndsAt = answering.EndsAt + (now - state.PausedAt),
            }
            : state.Paused;

    private static StudyState Send(WritingReport state, ReportSent sent, DateTimeOffset now)
    {
        var targetId = state.Ticket?.TargetId ?? sent.TargetId;
        if (ReportTarget.ContentOf(state.Paused, targetId) is not { } content)
            return state;
        var ticket =
            state.Ticket
            ?? new(
                now.ToString("yyyy-MM-dd-HHmmss-fff", null),
                now,
                null,
                ReportTarget.SubjectOf(state.Paused),
                targetId,
                content.Prompt,
                []
            );
        var messages = ticket.Messages.Add(new(true, sent.Text));
        return new CheckingReport(state.Paused, state.PausedAt, ticket with { Messages = messages, ClosedAt = null }, 1);
    }

    private static WritingReport Answer(CheckingReport state, Verdict verdict)
    {
        var (paused, pausedAt, ticket, _) = state;
        var corrected = ReportTarget.Correct(paused, verdict);
        var before = ReportTarget.ContentOf(paused, ticket.TargetId);
        var after = ReportTarget.ContentOf(corrected, ticket.TargetId);
        var change =
            verdict.Outcome == ReportOutcome.Fixed && before is not null && after is not null
                ? new ContentChange(before, after)
                : null;
        var reply = new TicketMessage(false, verdict.Message, verdict.Evidence, change);
        return new(corrected, pausedAt, ticket with { Messages = ticket.Messages.Add(reply) });
    }
}
