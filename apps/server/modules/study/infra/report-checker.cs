using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class ReportChecker(StudyClaude claude, IStudyNotes notes)
{
    public async Task<StudyEvent> CheckAsync(
        CheckingReport state,
        CancellationToken cancellation
    )
    {
        var subject = state.Ticket.Subject;
        var draft = await claude.AskAsync<ReportDraft>(
            new(
                state,
                subject,
                ReportPrompt.For(state),
                OutputSchemas.Report,
                JsonContext.Default.ReportDraft
            ),
            cancellation
        );
        return new ReportChecked(
            draft.ToVerdict(state, (source, image) => notes.Verifies(subject, source, image))
        );
    }
}
