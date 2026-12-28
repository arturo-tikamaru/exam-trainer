using System.Collections.Concurrent;
using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class RecordStore : IRecordStore
{
    private readonly AppSettings settings;
    private readonly ConcurrentDictionary<string, StudyRecord> records;

    public RecordStore(AppSettings settings)
    {
        this.settings = settings;
        var saved = Subjects
            .All.Select(settings.PastExamsOf)
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.json"))
            .Select(path => JsonFiles.Read(path, JsonContext.Default.StudyRecord))
            .OfType<StudyRecord>();
        records = new(saved.Select(record => KeyValuePair.Create(record.Id, record)));
    }

    public IReadOnlyList<RecordSummary> Summaries =>
        [.. records.Values.OrderByDescending(record => record.FinishedAt).Select(RecordSummary.Of)];

    public IEnumerable<StudyRecord> RecordsOf(Subject subject) =>
        records
            .Values.Where(record => record.Review.Exam.Subject == subject)
            .OrderByDescending(record => record.FinishedAt);

    public StudyRecord? Find(string id) => records.GetValueOrDefault(id);

    public StudyRecord? FindByQuestion(string questionId) =>
        records.Values.FirstOrDefault(record =>
            ReportTarget.QuestionOf(record.Review, questionId) is not null
        );

    public ImmutableArray<string> QuotesOf(Subject subject) =>
        [
            .. records
                .Values.Select(record => record.Review.Exam)
                .Where(exam => exam.Subject == subject)
                .SelectMany(exam => exam.Questions.Select(question => question.Source.Quote)),
        ];

    public void Save(StudyRecord record)
    {
        records[record.Id] = record;
        var folder = settings.PastExamsOf(record.Review.Exam.Subject);
        JsonFiles.Write(Path.Combine(folder, $"{record.Id}.json"), record, JsonContext.Default.StudyRecord);
    }
}
