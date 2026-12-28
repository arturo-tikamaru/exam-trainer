using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Application;

public sealed class JobGuard(IStudyJobs jobs, ActivityLog log)
{
    public Task<StudyEvent?> RunAsync(StudyState state, CancellationToken cancellation) =>
        RunAsync(() => jobs.RunAsync(state, cancellation), log, cancellation);

    public static async Task<StudyEvent?> RunAsync(
        Func<Task<StudyEvent?>> job,
        ActivityLog log,
        CancellationToken cancellation
    )
    {
        try
        {
            return await job();
        }
        catch (Exception error) when (!cancellation.IsCancellationRequested)
        {
            log.Error("job", error.ToString());
            return new ClaudeFailed(FailureReason.Unexpected);
        }
    }
}
