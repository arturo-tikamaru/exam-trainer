using ExamTrainer.Domain;
using ExamTrainer.Storage;

namespace ExamTrainer;

public sealed class TaskRequests(TaskBoard board, TopicStore topics)
{
    public IReadOnlyList<TopicChoice> Topics => topics.Choices;

    public void Take(StudyState session, StudyEvent happened)
    {
        if (happened is TopicsChosen chosen)
            topics.Choose(chosen);
        else if (TaskMachine.Start(session, happened, topics.ChosenOf) is { } started)
            board.Start(started);
    }
}
