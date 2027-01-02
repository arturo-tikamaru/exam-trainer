using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public interface ISessionStore
{
    StudyState Load();
    void Save(StudyState state);
}

public interface IRecordStore
{
    IReadOnlyList<RecordSummary> Summaries { get; }
    IEnumerable<StudyRecord> RecordsOf(Subject subject);
    StudyRecord? Find(string id);
    StudyRecord? FindByQuestion(string questionId);
    ImmutableArray<string> QuotesOf(Subject subject);
    void Save(StudyRecord record);
}

public interface IDeckStore
{
    IReadOnlyList<DeckSummary> Summaries { get; }
    ImmutableArray<string> FrontsOf(Subject subject);
    ImmutableArray<string> QuotesOf(Subject subject);
    ImmutableList<Card> Due(Subject subject);
    ImmutableList<Card> Add(Subject subject, ImmutableArray<CardDraft> drafts);
    void Grade(Subject subject, string id, bool isKnown);
    Card? Find(Subject subject, string id);
    void Replace(Subject subject, Card corrected);
}

public interface ITaskStore
{
    ImmutableList<BackgroundTask> All { get; }
    ImmutableArray<Question> QuestionsOf(Subject subject);
    void Save(ImmutableList<BackgroundTask> changed);
}

public interface ITicketStore
{
    IReadOnlyList<Ticket> All { get; }
    Ticket? Find(string id);
    void Save(Ticket ticket);
}

public interface ITopicStore
{
    IReadOnlyList<TopicChoice> Choices { get; }
    ImmutableArray<string>? ChosenOf(Subject subject);
    void Choose(TopicsChosen chosen);
}

public interface IOpinionStore
{
    ImmutableList<QuestionOpinion> NewestFirst { get; }
    void Save(QuestionOpinion opinion);
    void Forget(string questionId);
}

public interface IMaterialImport
{
    Task<int?> AddAsync(Stream zip, CancellationToken cancellation);
}
