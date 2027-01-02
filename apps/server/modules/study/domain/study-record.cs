using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed record StudyRecord(
    string Id,
    DateTimeOffset FinishedAt,
    Reviewing Review,
    ImmutableArray<Doubt> Doubts
);

public sealed record RecordSummary(
    string Id,
    DateTimeOffset FinishedAt,
    ExamMode Mode,
    Subject Subject,
    double OutOfTen,
    bool HasMistakes
)
{
    public static RecordSummary Of(StudyRecord record)
    {
        var (exam, _, mode, _) = record.Review;
        var result = record.Review.Result;
        var hasMistakes = result.Total < result.Maximum || record.Review.Guesses is not null;
        return new(record.Id, record.FinishedAt, mode, exam.Subject, result.OutOfTen, hasMistakes);
    }
}

public sealed record DeckSummary(Subject Subject, int Total, int Due);

public sealed record SessionView(
    StudyState State,
    ImmutableArray<Doubt> Doubts,
    IReadOnlyList<RecordSummary> Records,
    IReadOnlyList<DeckSummary> Decks,
    IReadOnlyList<Ticket> Tickets,
    IReadOnlyList<TaskSummary> Tasks,
    IReadOnlyList<TopicChoice> Topics,
    IReadOnlyList<QuestionOpinion> Opinions,
    Today? Today
);
