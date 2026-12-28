using System.Collections.Immutable;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using FsCheck.Xunit;
using Xunit;

namespace ExamTrainer.Tests;

public class ErrorReportingTests
{
    private const string Quote = "Una frase literal de los apuntes";
    private static readonly ReportSent Sent = new("La respuesta está mal", "c1");
    private static readonly ChoiceDraft Corrected = new(
        "Pregunta",
        ["A", "B", "C", "D"],
        3,
        "Ahora sí",
        new("Apuntes", "Tema 1", Quote)
    );

    [Property]
    public void The_clock_loses_nothing_however_long_the_pause(uint seconds)
    {
        var start = Start(ExamMode.Mock);
        var paused = StudyMachine.Apply(start, new ReportOpened(), Samples.Now);
        var later = Samples.Now.AddSeconds(seconds);
        var resumed = StudyMachine.Apply(paused, new ReportClosed(), later);
        var before = Assert.IsType<Answering>(start).EndsAt - Samples.Now;
        Assert.Equal(before, Assert.IsType<Answering>(resumed).EndsAt - later);
    }

    [Fact]
    public void Nothing_else_happens_while_the_exam_is_paused()
    {
        var paused = Next(Start(ExamMode.Mock), new ReportOpened());
        Assert.Null(ClaudeCapability.For(paused));
        Assert.Same(paused, Next(paused, new ExamSubmitted()));
        Assert.Same(paused, Next(paused, new AnswerGiven("c1", new(1, null))));
    }

    [Fact]
    public void A_corrected_question_changes_the_mark()
    {
        var review = Next(
            Start(ExamMode.Practice),
            new AnswerGiven("c1", new(3, null)),
            new ExamSubmitted()
        );
        Assert.Equal(1, Assert.IsType<Reviewing>(review).Result.Questions.Count(IsWrong));
        var fixedReview = Next(review, new ReportOpened(), Sent, Check(review, Corrected, true), new ReportClosed());
        Assert.Equal(0, Assert.IsType<Reviewing>(fixedReview).Result.Questions.Count(IsWrong));
    }

    [Fact]
    public void An_answer_is_cleared_only_when_its_options_change()
    {
        var start = Next(Start(ExamMode.Mock), new AnswerGiven("c1", new(1, null)));
        var changed = Corrected with { Options = ["A", "B", "C", "Otra"] };
        Assert.Contains("c1", AnswersAfter(start, Corrected).Keys);
        Assert.DoesNotContain("c1", AnswersAfter(start, changed).Keys);
    }

    [Fact]
    public void A_correction_without_a_real_quote_is_never_used()
    {
        var start = Start(ExamMode.Mock);
        var state = Next(start, new ReportOpened(), Sent);
        for (var attempt = 0; attempt < TaskMachine.MaxAttempts; attempt++)
            state = Next(state, Check(start, Corrected, false));
        Assert.Null(Assert.IsType<WritingReport>(state).Ticket!.Messages[^1].Change);
        Assert.Equal(start, Next(state, new ReportClosed()));
    }

    private static bool IsWrong(QuestionResult result) => result.Outcome == Outcome.Wrong;

    private static ImmutableDictionary<string, Answer> AnswersAfter(StudyState state, ChoiceDraft draft) =>
        Assert
            .IsType<Answering>(
                Next(state, new ReportOpened(), Sent, Check(state, draft, true), new ReportClosed())
            )
            .Answers;

    private static ReportChecked Check(StudyState paused, ChoiceDraft draft, bool isVerified)
    {
        var report = new CheckingReport(paused, Samples.Now, Samples.Ticket, 1);
        return new(new ReportDraft("fixed", "Corregida", Choice: draft).ToVerdict(report, (_, _) => isVerified));
    }

    private static StudyState Start(ExamMode mode) =>
        Samples.Run(
            new TaskOpened(new Ready(Samples.Mock with { Mode = mode }, Samples.Exam)),
            new ExamStarted()
        );

    private static StudyState Next(StudyState state, params IEnumerable<StudyEvent> events) =>
        events.Aggregate(state, (current, happened) => StudyMachine.Apply(current, happened, Samples.Now));
}
