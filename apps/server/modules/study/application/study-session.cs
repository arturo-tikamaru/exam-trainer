using System.Collections.Immutable;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Application;

public sealed class StudySession(
    StudyArchive archive, SessionWork work, TaskBoard board, TaskRequests requests,
    TodayPlan today, ISessionStore store, TimeProvider clock
)
{
    private readonly Lock gate = new();
    private StudyState state = store.Load();
    private ImmutableArray<Doubt> doubts = [];

    public SessionView View => Read(() => archive.Show(state, doubts, board.Summaries, requests.Topics, today.Show(board.Summaries)));

    public bool IsIdle => Now.State is Choosing or ChoosingCards or BrowsingTickets;

    public (StudyState State, ImmutableArray<Doubt> Doubts) Now => Read(() => (state, doubts));

    public void Apply(StudyEvent happened)
    {
        lock (gate)
        {
            requests.Take(state, happened);
            if (happened is QuestionJudged judged)
                archive.Judge(judged);
            var (before, now) = (state, clock.GetUtcNow());
            state = StudyMachine.Apply(before, happened, now);
            if (state == before)
                return;
            store.Save(state);
            archive.Keep(before, happened, state);
            if (before is Ready && state is Taking)
                board.Finish(before);
            if (state.GetType() != before.GetType())
                Enter(state);
            else if (state is CheckingReport)
                work.Run(state, Apply);
        }
    }

    public void Open(string recordId)
    {
        lock (gate)
        {
            if (state is not Choosing || archive.Open(recordId) is not { } found)
                return;
            doubts = found.Doubts;
            Apply(new RecordOpened(found.Review));
        }
    }

    public void OpenTask(string taskId)
    {
        lock (gate)
        {
            if (state is not (Choosing or ChoosingCards) || board.Find(taskId) is not { } prepared)
                return;
            Apply(new TaskOpened(archive.Refresh(prepared)));
            if (state is StudyingCards)
                board.Finish(prepared);
        }
    }

    public void UpdateTicket(string ticketId, bool isClosing)
    {
        lock (gate)
        {
            if (isClosing)
                archive.CloseTicket(ticketId);
            else if (state is BrowsingTickets && archive.OpenTicket(ticketId) is { } opened)
                Apply(opened);
        }
    }

    public void Add(Doubt doubt)
    {
        lock (gate)
        {
            doubts = doubts.Add(doubt);
            archive.Keep(state, doubts);
        }
    }

    private T Read<T>(Func<T> read)
    {
        lock (gate) return read();
    }

    private void Enter(StudyState entered)
    {
        work.Restart();
        if (entered is Choosing or Ready)
            doubts = [];
        archive.Keep(entered, doubts);
        work.Run(entered, Apply);
    }
}
