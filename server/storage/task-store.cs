using System.Collections.Immutable;
using ExamTrainer.Domain;

namespace ExamTrainer.Storage;

public sealed class TaskStore(AppSettings settings)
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
