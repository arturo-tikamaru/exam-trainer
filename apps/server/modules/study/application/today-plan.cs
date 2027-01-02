using System.Collections.Concurrent;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Application;

public sealed class TodayPlan(
    IRecordStore records,
    IDeckStore decks,
    ITopicStore topics,
    IStudyNotes notes,
    TimeProvider clock
)
{
    private readonly ConcurrentDictionary<(Subject, string), string?> topicByQuote = new();

    public Today? Show(IReadOnlyList<TaskSummary> tasks)
    {
        var now = clock.GetUtcNow();
        var upcoming = Subjects.All.Where(subject => !Subjects.IsOver(subject, now)).OrderBy(Subjects.ExamDayOf).ToList();
        if (upcoming.Count == 0)
            return null;
        var due = decks.Summaries.Where(deck => deck.Due > 0 && upcoming.Contains(deck.Subject));
        return new(
            tasks.Any(task => task.Job is ExamJob) ? null : Suggest(upcoming, now),
            [.. due.OrderBy(deck => Subjects.ExamDayOf(deck.Subject))]
        );
    }

    private ExamSuggestion? Suggest(IEnumerable<Subject> upcoming, DateTimeOffset now)
    {
        var pending = upcoming.Where(subject =>
            topics.ChosenOf(subject) is not { IsEmpty: true }
            && !records.RecordsOf(subject).Any(record => Subjects.IsSameDay(record.FinishedAt, now))
        );
        return pending.Select(subject => new ExamSuggestion(subject, WeakestOf(subject))).FirstOrDefault();
    }

    private TopicOption? WeakestOf(Subject subject)
    {
        var chosen = topics.ChosenOf(subject);
        var practice = notes.PracticeOf(subject);
        var marks = records
            .RecordsOf(subject)
            .SelectMany(record => TopicMarks.Of(
                record.Review,
                question => practice.IsOutdated(question) ? null : TopicOf(subject, question)
            ))
            .Where(mark => chosen is null || chosen.Value.Contains(mark.Topic));
        var weakest = TopicMarks.WeakestOf(marks);
        return notes
            .TopicsOf(subject)
            .Where(topic => topic.Id == weakest)
            .Select(topic => new TopicOption(topic.Id, topic.Title, topic.Warning))
            .FirstOrDefault();
    }

    private string? TopicOf(Subject subject, Question question) =>
        topicByQuote.GetOrAdd(
            (subject, question.Source.Quote),
            key => notes
                .PartsOf(key.Item1)
                .FirstOrDefault(part => part.Topic is not null && Quotes.IsIn(part.Simplified, key.Item2))
                ?.Topic
        );
}
