using ExamTrainer.Claude;
using ExamTrainer.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public class ReportLimitsTests
{
    private static readonly ReportSent Sent = new("La respuesta está mal", "c1");

    [Fact]
    public void Claude_only_reads_the_notes_to_check_a_report()
    {
        var checking = Next(Start(ExamMode.Mock), new ReportOpened(), Sent);
        var capability = Assert.IsType<ClaudeCapability>(ClaudeCapability.For(checking));
        Assert.Equal(["Read", "Glob", "Grep"], capability.Tools);
        Assert.False(capability.CanReadPastExams);
    }

    [Fact]
    public void Only_questions_and_cards_can_be_reported()
    {
        Assert.IsType<Choosing>(Next(new Choosing(), new ReportOpened()));
        var writing = Next(Start(ExamMode.Mock), new ReportOpened());
        Assert.Same(writing, Next(writing, new ReportSent("Está mal", "unknown")));
    }

    [Fact]
    public void Nothing_is_right_or_wrong_without_a_quote_from_the_notes()
    {
        var report = new CheckingReport(Start(ExamMode.Mock), Samples.Now, Samples.Ticket, 1);
        var draft = new ReportDraft("correct", "Está bien", Samples.Notes);
        Assert.NotNull(draft.ToVerdict(report, (_, _) => true)?.Evidence);
        Assert.Null(draft.ToVerdict(report, (_, _) => false));
        Assert.Null((draft with { Source = null }).ToVerdict(report, (_, _) => true));
    }

    [Fact]
    public void The_conversation_goes_on_until_the_student_leaves()
    {
        var reply = new ReportChecked(new(ReportOutcome.Asking, "¿Qué opción ves mal?"));
        var state = Next(Start(ExamMode.Mock), new ReportOpened(), Sent, reply, Sent, reply);
        var ticket = Assert.IsType<WritingReport>(state).Ticket;
        Assert.Equal([true, false, true, false], ticket!.Messages.Select(message => message.IsFromStudent));
        Assert.IsType<Answering>(Next(state, new ReportLeft()));
    }

    private static StudyState Start(ExamMode mode) =>
        Samples.Run(
            new TaskOpened(new Ready(Samples.Mock with { Mode = mode }, Samples.Exam)),
            new ExamStarted()
        );

    private static StudyState Next(StudyState state, params IEnumerable<StudyEvent> events) =>
        events.Aggregate(state, (current, happened) => StudyMachine.Apply(current, happened, Samples.Now));
}
