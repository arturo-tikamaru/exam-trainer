using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class TaskStore(AppSettings settings) : ITaskStore
{
    private readonly string path = Path.Combine(settings.StudyFolder, "tasks.json");
    private volatile ImmutableList<BackgroundTask>? tasks;

    public ImmutableList<BackgroundTask> All =>
        tasks ??= JsonFiles.Read(path, JsonContext.Default.ImmutableListBackgroundTask) ?? [];

    public ImmutableArray<Question> QuestionsOf(Subject subject) =>
        [
            .. All.Select(task => task.State)
                .OfType<Ready>()
                .Where(ready => ready.Exam.Subject == subject)
                .SelectMany(ready => ready.Exam.Questions),
        ];

    public void Save(ImmutableList<BackgroundTask> changed)
    {
        tasks = changed;
        JsonFiles.Write(path, changed, JsonContext.Default.ImmutableListBackgroundTask);
    }
}
