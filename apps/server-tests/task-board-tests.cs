using ExamTrainer.Agent.Infra;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Application;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class TaskBoardTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("tasks-").FullName;
    private readonly AppSettings settings;

    public TaskBoardTests() => settings = new(folder, "obscura", "claude", 5318, new("https://example.com/"));

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public void An_invalid_exam_is_retried_and_then_given_up()
    {
        StudyState state = new Generating(Samples.Mock, 1);
        for (var attempt = 1; attempt < TaskMachine.MaxAttempts; attempt++)
            state = Assert.IsType<Generating>(TaskMachine.Apply(state, new ExamDrafted(null)));
        state = TaskMachine.Apply(state, new ExamDrafted(null));
        Assert.Equal(FailureReason.InvalidDraft, Assert.IsType<Failed>(state).Reason);
        Assert.Equal(new Generating(Samples.Mock, 1), TaskMachine.Retry(state));
    }

    [Fact]
    public void Asking_for_an_exam_does_not_move_the_session()
    {
        Assert.IsType<Choosing>(Samples.Run(new ExamRequested(Samples.Mock)));
        Assert.IsType<Generating>(TaskMachine.Start(new Choosing(), new ExamRequested(Samples.Mock), _ => null));
        Assert.Null(TaskMachine.Start(new Reviewing(Samples.Exam, [], ExamMode.Mock, []), new ExamRequested(Samples.Mock), _ => null));
    }

    [Fact]
    public void Only_the_first_pending_task_is_working()
    {
        var summaries = TaskSummary.Of([
            new("a", new Ready(Samples.Mock, Samples.Exam)),
            new("b", new Generating(Samples.Mock, 1)),
            new("c", new GeneratingCards(Subject.CetaceanBiology, 1)),
            new("d", new Failed(new CardsJob(Subject.CetaceanBiology), FailureReason.Offline)),
        ]);
        Assert.Equal(
            [BackgroundStatus.Ready, BackgroundStatus.Working, BackgroundStatus.Queued, BackgroundStatus.Failed],
            summaries.Select(summary => summary.Status)
        );
    }

    [Fact]
    public async Task Tasks_run_one_after_another_and_survive_a_restart()
    {
        await using (var board = Board())
        {
            board.Start(new Generating(Samples.Mock, 1));
            board.Start(new GeneratingCards(Subject.PhysicalOceanography, 1));
            await WaitAsync(() => board.Summaries.All(task => task.Status == BackgroundStatus.Failed));
        }
        await using var reopened = Board();
        Assert.Equal(2, reopened.Summaries.Count);
        Assert.All(reopened.Summaries, task => Assert.Equal(FailureReason.NotesMissing, task.Reason));
        reopened.Discard(reopened.Summaries[0].Id);
        Assert.IsType<CardsJob>(Assert.Single(reopened.Summaries).Job);
    }

    [Fact]
    public void Prepared_questions_are_known_so_they_are_not_repeated()
    {
        new TaskStore(settings).Save([new("a", new Ready(Samples.Mock, Samples.Exam))]);
        Assert.Equal(5, new TaskStore(settings).QuestionsOf(Subject.CetaceanBiology).Length);
        Assert.Empty(new TaskStore(settings).QuestionsOf(Subject.CoastalPlanning));
    }

    private TaskBoard Board()
    {
        var log = new ActivityLog(settings, TimeProvider.System);
        var (store, notes) = (new TaskStore(settings), new StudyNotes(settings, log));
        var (records, decks) = (new RecordStore(settings), new DeckStore(settings, TimeProvider.System));
        var claude = new StudyClaude(settings, new ClaudeProgram(settings, new ClaudeProcess(log)));
        var jobs = new ClaudeJobs(claude, new ReportChecker(claude, notes), decks, new(notes, records, decks, store, new OpinionStore(settings)), notes);
        return new(store, new JobGuard(jobs, log), log);
    }

    private static async Task WaitAsync(Func<bool> isDone)
    {
        for (var tries = 0; tries < 100 && !isDone(); tries++)
            await Task.Delay(50);
        Assert.True(isDone());
    }
}
