using System.Text.Json.Serialization;
using ExamTrainer.Core;

namespace ExamTrainer.Study.Domain;

public sealed record BackgroundTask(string Id, StudyState State)
{
    [JsonIgnore]
    public bool IsPending => State is Generating or GeneratingCards;

    public static Job JobOf(StudyState state) =>
        state switch
        {
            Generating s => new ExamJob(s.Request),
            Ready s => new ExamJob(s.Request),
            GeneratingCards s => new CardsJob(s.Subject, s.Topics),
            StudyingCards s => new CardsJob(s.Subject),
            Failed s => s.Job,
            _ => throw new InvalidOperationException($"{state.GetType().Name} is not a background task"),
        };
}

[JsonConverter(typeof(JsonStringEnumConverter<BackgroundStatus>))]
public enum BackgroundStatus
{
    [JsonStringEnumMemberName("queued")] Queued,
    [JsonStringEnumMemberName("working")] Working,
    [JsonStringEnumMemberName("ready")] Ready,
    [JsonStringEnumMemberName("failed")] Failed,
}

public sealed record TaskSummary(string Id, Job Job, BackgroundStatus Status, FailureReason? Reason)
{
    public static IReadOnlyList<TaskSummary> Of(IReadOnlyList<BackgroundTask> tasks)
    {
        var working = tasks.FirstOrDefault(task => task.IsPending);
        return
        [
            .. tasks.Select(task => new TaskSummary(
                task.Id,
                BackgroundTask.JobOf(task.State),
                task.State switch
                {
                    Failed => BackgroundStatus.Failed,
                    Generating or GeneratingCards when task == working => BackgroundStatus.Working,
                    Generating or GeneratingCards => BackgroundStatus.Queued,
                    _ => BackgroundStatus.Ready,
                },
                (task.State as Failed)?.Reason
            )),
        ];
    }
}
