using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class TopicStore(AppSettings settings, IStudyNotes notes) : ITopicStore
{
    private readonly string path = Path.Combine(settings.StudyFolder, "topics.json");
    private volatile ImmutableList<TopicsChosen>? saved;

    public IReadOnlyList<TopicChoice> Choices =>
        [
            .. Subjects.All.Select(subject => new TopicChoice(
                subject,
                [.. notes.TopicsOf(subject).Select(topic => new TopicOption(topic.Id, topic.Title, topic.Warning))],
                ChosenOf(subject) ?? IdsOf(subject)
            )),
        ];

    private ImmutableList<TopicsChosen> Saved =>
        saved ??= JsonFiles.Read(path, JsonContext.Default.ImmutableListTopicsChosen) ?? [];

    public ImmutableArray<string>? ChosenOf(Subject subject)
    {
        var all = IdsOf(subject);
        if (Saved.Find(choice => choice.Subject == subject) is not { } chosen)
            return null;
        var known = all.Where(chosen.Topics.Contains).ToImmutableArray();
        return known.Length == all.Length ? null : known;
    }

    public void Choose(TopicsChosen chosen)
    {
        saved = Saved.RemoveAll(choice => choice.Subject == chosen.Subject).Add(chosen);
        JsonFiles.Write(path, saved, JsonContext.Default.ImmutableListTopicsChosen);
    }

    private ImmutableArray<string> IdsOf(Subject subject) =>
        [.. notes.TopicsOf(subject).Select(topic => topic.Id)];
}
