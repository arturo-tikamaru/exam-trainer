using System.Collections.Immutable;
using System.Text.Json.Serialization;
using ExamTrainer.Core;

namespace ExamTrainer.Study.Domain;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ExamRequested), "exam-requested")]
[JsonDerivedType(typeof(ExamStarted), "exam-started")]
[JsonDerivedType(typeof(AnswerGiven), "answer-given")]
[JsonDerivedType(typeof(AnswerCleared), "answer-cleared")]
[JsonDerivedType(typeof(AnswerRated), "answer-rated")]
[JsonDerivedType(typeof(QuestionOpened), "question-opened")]
[JsonDerivedType(typeof(ExamSubmitted), "exam-submitted")]
[JsonDerivedType(typeof(Closed), "closed")]
[JsonDerivedType(typeof(ExamsVisited), "exams-visited")]
[JsonDerivedType(typeof(CardsVisited), "cards-visited")]
[JsonDerivedType(typeof(CardsRequested), "cards-requested")]
[JsonDerivedType(typeof(TopicsChosen), "topics-chosen")]
[JsonDerivedType(typeof(CardRevealed), "card-revealed")]
[JsonDerivedType(typeof(CardGraded), "card-graded")]
[JsonDerivedType(typeof(ReportOpened), "report-opened")]
[JsonDerivedType(typeof(ReportSent), "report-sent")]
[JsonDerivedType(typeof(ReportLeft), "report-left")]
[JsonDerivedType(typeof(ReportClosed), "report-closed")]
[JsonDerivedType(typeof(TicketsVisited), "tickets-visited")]
[JsonDerivedType(typeof(QuestionJudged), "question-judged")]
public abstract record StudyEvent;

public sealed record ExamRequested(ExamRequest Request) : StudyEvent;

public sealed record ExamStarted : StudyEvent;

public sealed record AnswerGiven(string QuestionId, Answer Answer) : StudyEvent;

public sealed record AnswerCleared(string QuestionId) : StudyEvent;

public sealed record AnswerRated(string QuestionId, bool IsUnsure) : StudyEvent;

public sealed record QuestionOpened(int Position) : StudyEvent;

public sealed record ExamSubmitted : StudyEvent;

public sealed record Closed : StudyEvent;

public sealed record ExamsVisited : StudyEvent;

public sealed record CardsVisited : StudyEvent;

public sealed record CardsRequested(Subject Subject) : StudyEvent;

public sealed record TopicsChosen(Subject Subject, ImmutableArray<string> Topics) : StudyEvent;

public sealed record CardRevealed : StudyEvent;

public sealed record CardGraded(bool IsKnown) : StudyEvent;

public sealed record ReportOpened : StudyEvent;

public sealed record ReportSent(string Text, string TargetId) : StudyEvent;

public sealed record ReportLeft : StudyEvent;

public sealed record ReportClosed : StudyEvent;

public sealed record TicketsVisited : StudyEvent;

public sealed record QuestionJudged(string QuestionId, Opinion? Opinion, string Text) : StudyEvent;

public sealed record TicketOpened(StudyState Paused, Ticket Ticket) : StudyEvent;

public sealed record ReportChecked(Verdict? Verdict) : StudyEvent;

public sealed record TaskOpened(StudyState State) : StudyEvent;

public sealed record ExamDrafted(Exam? Exam) : StudyEvent;

public sealed record EssaysGraded(ImmutableArray<EssayGrade> Grades) : StudyEvent;

public sealed record ClaudeFailed(FailureReason Reason) : StudyEvent;

public sealed record CardsRejected : StudyEvent;

public sealed record RecordOpened(Reviewing Review) : StudyEvent;

public sealed record DeckOpened(Subject Subject, ImmutableList<Card> Cards) : StudyEvent;
