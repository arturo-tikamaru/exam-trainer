using System.Collections.Immutable;
using ExamTrainer.Claude;
using ExamTrainer.Domain;
using ExamTrainer.Logging;
using ExamTrainer.Storage;

namespace ExamTrainer;

public sealed class TaskBoard : IAsyncDisposable
{
    public const int MaxPending = 4;
    private readonly Lock gate = new();
    private readonly TaskStore store;
    private readonly JobGuard jobs;
    private readonly ActivityLog log;
    private (string Id, CancellationTokenSource Work, Task Done)? running;
    private bool isStopping;

    public TaskBoard(TaskStore store, JobGuard jobs, ActivityLog log)
    {
        (this.store, this.jobs, this.log) = (store, jobs, log);
        Change(tasks => tasks);
    }

    public IReadOnlyList<TaskSummary> Summaries => TaskSummary.Of(store.All);

    public void Start(StudyState state) =>
        Change(tasks =>
            tasks.Count(task => task.IsPending) < MaxPending
                ? tasks.Add(new(Guid.NewGuid().ToString("N"), state))
                : tasks
        );

    public void Retry(string id) => Change(tasks => Move(tasks, id, TaskMachine.Retry));

    public void Discard(string id) => Change(tasks => tasks.RemoveAll(task => task.Id == id));

    public void Finish(StudyState opened) =>
        Change(tasks => tasks.RemoveAll(task => ReferenceEquals(task.State, opened)));

    public StudyState? Find(string id) => store.All.Find(task => task.Id == id)?.State;

    public async ValueTask DisposeAsync()
    {
        Task? done;
        lock (gate)
        {
            isStopping = true;
            _ = running?.Work.CancelAsync();
            done = running?.Done;
        }
        if (done is not null)
            await done;
    }

    private void Change(Func<ImmutableList<BackgroundTask>, ImmutableList<BackgroundTask>> next)
    {
        lock (gate)
        {
            var changed = next(store.All);
            if (changed != store.All)
                store.Save(changed);
            if (running is { } current && Find(current.Id) is null)
                _ = current.Work.CancelAsync();
            if (isStopping || running is not null || changed.Find(task => task.IsPending) is not { } first)
                return;
            var work = new CancellationTokenSource();
            running = (first.Id, work, Task.Run(() => RunAsync(first, work.Token)));
        }
    }

    private async Task RunAsync(BackgroundTask task, CancellationToken cancellation)
    {
        StudyEvent? happened = null;
        try
        {
            happened = await jobs.RunAsync(task.State, cancellation);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        Change(tasks =>
        {
            running = null;
            return happened is null ? tasks : Move(tasks, task.Id, state => TaskMachine.Apply(state, happened));
        });
    }

    private ImmutableList<BackgroundTask> Move(
        ImmutableList<BackgroundTask> tasks,
        string id,
        Func<StudyState, StudyState> next
    )
    {
        if (tasks.Find(task => task.Id == id) is not { } task)
            return tasks;
        var (before, after) = (task.State, next(task.State));
        log.Note("task", $"{before.GetType().Name} > {after.GetType().Name} {(after as Failed)?.Reason}".Trim());
        return tasks.Replace(task, task with { State = after });
    }
}
