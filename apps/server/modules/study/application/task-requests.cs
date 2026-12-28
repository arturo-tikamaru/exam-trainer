using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Application;

public sealed class TaskRequests(TaskBoard board, ITopicStore topics)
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
