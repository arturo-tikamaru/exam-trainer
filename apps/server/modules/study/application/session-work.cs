using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Application;

public sealed class SessionWork(JobGuard jobs) : IDisposable
{
    private CancellationTokenSource work = new();

    public CancellationToken Token => work.Token;

    public void Restart()
    {
        work.Cancel();
        work = new();
    }

    public void Run(StudyState state, Action<StudyEvent> finish)
    {
        var token = work.Token;
        _ = Task.Run(async () =>
        {
            if (await jobs.RunAsync(state, token) is { } happened && !token.IsCancellationRequested)
                finish(happened);
        }, token);
    }

    public void Dispose() => work.Dispose();
}
