using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed record ReportDraft(
    string Outcome,
    string Message,
    Source? Source = null,
    ChoiceDraft? Choice = null,
    EssayDraft? Essay = null,
    EssayGrade? Grade = null,
    CardDraft? Card = null
)
{
    public Verdict? ToVerdict(CheckingReport report, Func<Source, string?, bool> isVerified) =>
        Outcome switch
        {
            "correct" when Source is { } source && isVerified(source, null) => new(
                ReportOutcome.Correct,
                Message,
                source
            ),
            "asking" => new(ReportOutcome.Asking, Message),
            "fixed" when report.Paused is StudyingCards cards => FixCard(
                cards.Queue.Find(card => card.Id == report.Ticket.TargetId),
                isVerified
            ),
            "fixed" => FixQuestion(report, isVerified),
            _ => null,
        };

    private Verdict? FixCard(Card? card, Func<Source, string?, bool> isVerified) =>
        card is not null && Card is { } draft && isVerified(draft.Source, draft.Image)
            ? new(
                ReportOutcome.Fixed,
                Message,
                draft.Source,
                Card: card with { Front = draft.Front, Back = draft.Back, Source = draft.Source, Image = draft.Image }
            )
            : null;

    private Verdict? FixQuestion(CheckingReport report, Func<Source, string?, bool> isVerified)
    {
        var targetId = report.Ticket.TargetId;
        var question = ReportTarget.QuestionOf(report.Paused, targetId);
        Question? corrected = (question, Choice, Essay) switch
        {
            (ChoiceQuestion, { IsValid: true } draft, _) when isVerified(draft.Source, draft.Image) =>
                draft.ToQuestion(targetId),
            (EssayQuestion essay, _, { } draft) when draft.Confirm(isVerified) is { } confirmed => confirmed.ToQuestion(
                essay.Id,
                essay.Points
            ) with
            {
                Sketch = draft.Image == essay.Image ? essay.Sketch : null,
                Diagram = draft.Image == essay.Image ? essay.Diagram : null,
            },
            _ => null,
        };
        var mustGrade =
            question is EssayQuestion
            && report.Paused is Reviewing review
            && review.Answers.ContainsKey(targetId);
        if (corrected is null || (mustGrade && Grade is null))
            return null;
        var grade = mustGrade ? Grade! with { QuestionId = targetId } : null;
        return new(ReportOutcome.Fixed, Message, corrected.Source, corrected, grade);
    }
}
