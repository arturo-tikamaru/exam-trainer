using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Tests;

public static class Samples
{
    public static readonly DateTimeOffset Now = new(2027, 1, 2, 10, 0, 0, TimeSpan.Zero);
    public static readonly Source Notes = new("Apuntes", "Tema 1", "Una frase literal de los apuntes");
    public static readonly ExamRequest Mock = new(
        Subject.CetaceanBiology,
        ExamFormat.Brief,
        ExamMode.Mock
    );
    public static readonly ExamRequest Practice = Mock with { Mode = ExamMode.Practice };
    public static readonly Exam Exam = new(
        Subject.CetaceanBiology,
        "Cetáceos",
        25,
        1.0 / 3,
        5,
        [
            Choice("c1", 1),
            Choice("c2", 2),
            Choice("c3", 3),
            Choice("c4", 0),
            new EssayQuestion("e1", "Explica el buceo", Notes, 2.5, ["a", "b", "c", "d", "e"]),
        ]
    );

    public static readonly ImmutableDictionary<string, Answer> NoAnswers = ImmutableDictionary<string, Answer>.Empty;

    public static readonly Ticket Ticket = new(
        "t1",
        Now,
        null,
        Subject.CetaceanBiology,
        "c1",
        "Pregunta",
        [new(true, "Está mal")]
    );

    public static readonly ImmutableArray<StudyEvent> Events =
    [
        new ExamRequested(Mock),
        new TaskOpened(new Ready(Mock, Exam)),
        new TaskOpened(new Ready(Practice, Exam)),
        new TaskOpened(new Generating(Mock, 1)),
        new ExamDrafted(Exam),
        new ExamStarted(),
        new AnswerGiven("c1", new(1, null)),
        new AnswerGiven("e1", new(null, "Bradicardia")),
        new AnswerGiven("unknown", new(1, null)),
        new AnswerCleared("c1"),
        new QuestionOpened(3),
        new QuestionOpened(-1),
        new QuestionOpened(99),
        new ExamSubmitted(),
        new EssaysGraded([]),
        new ClaudeFailed(FailureReason.Offline),
        new Closed(),
        new CardsVisited(),
        new ExamsVisited(),
        new CardsRequested(Subject.CetaceanBiology),
        new CardsRejected(),
        new DeckOpened(Subject.CetaceanBiology, [Card("a"), Card("b")]),
        new DeckOpened(Subject.CetaceanBiology, []),
        new CardRevealed(),
        new CardGraded(true),
        new CardGraded(false),
        new ReportOpened(),
        new ReportSent("Está mal", "c1"),
        new ReportSent("No va", "a"),
        new ReportChecked(null),
        new ReportChecked(new(ReportOutcome.Correct, "Está bien", Notes)),
        new ReportLeft(),
        new ReportClosed(),
        new TicketsVisited(),
        new QuestionJudged("c1", Opinion.Easy, ""),
    ];

    public static Card Card(string id) => new(id, "Pregunta", "Respuesta", Notes, 0, Now);

    public static StudyState Run(params IEnumerable<StudyEvent> events) =>
        events.Aggregate(
            (StudyState)new Choosing(),
            (state, happened) => StudyMachine.Apply(state, happened, Now)
        );

    private static ChoiceQuestion Choice(string id, int correct) =>
        new(id, "Pregunta", Notes, ["A", "B", "C", "D"], correct, "Porque sí");
}
