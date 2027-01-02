using ExamTrainer.Agent.Application;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class ClaudeJobs(
    StudyClaude claude,
    ReportChecker reports,
    IDeckStore decks,
    StudyMaterial material,
    IStudyNotes notes
) : IStudyJobs
{
    public async Task<StudyEvent?> RunAsync(StudyState state, CancellationToken cancellation)
    {
        try
        {
            return state switch
            {
                Generating s => await DraftExamAsync(s, cancellation),
                Grading s => await GradeAsync(s, cancellation),
                GeneratingCards s => await DraftCardsAsync(s, cancellation),
                CheckingReport s => await reports.CheckAsync(s, cancellation),
                _ => null,
            };
        }
        catch (ClaudeException error) when (error.Code == FailureReason.InvalidDraft)
        {
            return state switch
            {
                Generating => new ExamDrafted(null),
                GeneratingCards => new CardsRejected(),
                CheckingReport => new ReportChecked(null),
                _ => new ClaudeFailed(error.Code),
            };
        }
        catch (ClaudeException error)
        {
            return new ClaudeFailed(error.Code);
        }
    }

    private async Task<StudyEvent> DraftExamAsync(Generating state, CancellationToken cancellation)
    {
        var draft = await claude.AskAsync<ExamDraft>(
            new(
                state,
                state.Request.Subject,
                Prompts.ForExam(state.Request, material.ForExam(state.Request)),
                OutputSchemas.Exam,
                JsonContext.Default.ExamDraft
            ),
            cancellation
        );
        return new ExamDrafted(
            draft
                .ToExam(
                    state.Request,
                    (source, image) => notes.Verifies(state.Request.Subject, source, image, state.Request.Topics)
                )
                ?.WithPractice(notes.PracticeOf(state.Request.Subject))
        );
    }

    private async Task<StudyEvent> GradeAsync(Grading state, CancellationToken cancellation)
    {
        var draft = await claude.AskAsync<GradesDraft>(
            new(
                state,
                state.Exam.Subject,
                Prompts.ForGrading(state),
                OutputSchemas.Grades,
                JsonContext.Default.GradesDraft
            ),
            cancellation
        );
        return new EssaysGraded(draft.Grades);
    }

    private async Task<StudyEvent> DraftCardsAsync(
        GeneratingCards state,
        CancellationToken cancellation
    )
    {
        var draft = await claude.AskAsync<CardsDraft>(
            new(
                state,
                state.Subject,
                Prompts.ForCards(decks.FrontsOf(state.Subject), material.ForCards(state.Subject, state.Topics)),
                OutputSchemas.Cards,
                JsonContext.Default.CardsDraft
            ),
            cancellation
        );
        cancellation.ThrowIfCancellationRequested();
        var verified = draft.Cards.Where(card => notes.Verifies(state.Subject, card.Source, card.Image, state.Topics));
        var added = decks.Add(state.Subject, [.. verified]);
        return added.IsEmpty ? new CardsRejected() : new DeckOpened(state.Subject, added);
    }
}
