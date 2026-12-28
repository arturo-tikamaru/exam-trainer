using System.Collections.Immutable;
using ExamTrainer.Core;

namespace ExamTrainer.Study.Domain;

public static class TaskMachine
{
    public const int MaxAttempts = 3;

    public static StudyState? Start(
        StudyState session,
        StudyEvent happened,
        Func<Subject, ImmutableArray<string>?> topicsOf
    ) =>
        (session, happened) switch
        {
            (Choosing, ExamRequested { Request: var asked })
                when Narrow(topicsOf(asked.Subject), asked.Topics) is var topics && topics is not { IsEmpty: true } =>
                new Generating(asked with { Topics = topics }, 1),
            (ChoosingCards, CardsRequested { Subject: var subject })
                when topicsOf(subject) is var topics && topics is not { IsEmpty: true } =>
                new GeneratingCards(subject, 1, topics),
            _ => null,
        };

    private static ImmutableArray<string>? Narrow(ImmutableArray<string>? chosen, ImmutableArray<string>? asked) =>
        chosen is { } allowed && asked is { } wanted ? wanted.RemoveAll(id => !allowed.Contains(id)) : asked ?? chosen;

    public static StudyState Retry(StudyState state) =>
        state switch
        {
            Failed { Job: ExamJob job } => new Generating(job.Request, 1),
            Failed { Job: CardsJob job } => new GeneratingCards(job.Subject, 1, job.Topics),
            _ => state,
        };

    public static StudyState Apply(StudyState state, StudyEvent happened) =>
        (state, happened) switch
        {
            (Generating s, ExamDrafted { Exam: { } exam }) => new Ready(s.Request, exam),
            (Generating s, ExamDrafted) when s.Attempt < MaxAttempts => s with { Attempt = s.Attempt + 1 },
            (GeneratingCards, DeckOpened { Cards.IsEmpty: false } e) => CardStudy.Open(e),
            (GeneratingCards s, CardsRejected) when s.Attempt < MaxAttempts => s with { Attempt = s.Attempt + 1 },
            (Generating or GeneratingCards, ExamDrafted or CardsRejected) => Fail(state, FailureReason.InvalidDraft),
            (Generating or GeneratingCards, ClaudeFailed e) => Fail(state, e.Reason),
            _ => state,
        };

    private static Failed Fail(StudyState state, FailureReason reason) =>
        new(BackgroundTask.JobOf(state), reason);
}
