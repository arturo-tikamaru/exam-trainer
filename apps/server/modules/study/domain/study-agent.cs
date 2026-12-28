using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed record DoubtAsked(
    StudyState State,
    Exam Exam,
    int Number,
    string Text,
    ImmutableArray<Doubt> Previous
);

public interface IStudyJobs
{
    Task<StudyEvent?> RunAsync(StudyState state, CancellationToken cancellation);
}

public interface IDoubtAnswers
{
    Task<Reply> AnswerAsync(DoubtAsked asked, CancellationToken cancellation);
}
