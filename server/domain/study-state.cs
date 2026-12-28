using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace ExamTrainer.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<FailureReason>))]
public enum FailureReason
{
    [JsonStringEnumMemberName("claude-missing")] ClaudeMissing,
    [JsonStringEnumMemberName("notes-missing")] NotesMissing,
    [JsonStringEnumMemberName("signed-out")] SignedOut,
    [JsonStringEnumMemberName("limit-reached")] LimitReached,
    [JsonStringEnumMemberName("timed-out")] TimedOut,
    [JsonStringEnumMemberName("offline")] Offline,
    [JsonStringEnumMemberName("invalid-draft")] InvalidDraft,
    [JsonStringEnumMemberName("unexpected")] Unexpected,
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "name")]
[JsonDerivedType(typeof(Choosing), "choosing")]
[JsonDerivedType(typeof(Generating), "generating")]
[JsonDerivedType(typeof(Failed), "failed")]
[JsonDerivedType(typeof(Ready), "ready")]
[JsonDerivedType(typeof(Answering), "answering")]
[JsonDerivedType(typeof(Practicing), "practicing")]
[JsonDerivedType(typeof(Grading), "grading")]
[JsonDerivedType(typeof(Reviewing), "reviewing")]
[JsonDerivedType(typeof(ChoosingCards), "choosing-cards")]
[JsonDerivedType(typeof(GeneratingCards), "generating-cards")]
[JsonDerivedType(typeof(StudyingCards), "studying-cards")]
[JsonDerivedType(typeof(WritingReport), "writing-report")]
[JsonDerivedType(typeof(CheckingReport), "checking-report")]
[JsonDerivedType(typeof(BrowsingTickets), "browsing-tickets")]
public abstract record StudyState;

public sealed record Choosing : StudyState;

public sealed record Generating(ExamRequest Request, int Attempt) : StudyState;

public sealed record Failed(Job Job, FailureReason Reason) : StudyState;

public sealed record Ready(ExamRequest Request, Exam Exam) : StudyState;

public abstract record Taking(
    Exam Exam,
    ImmutableDictionary<string, Answer> Answers,
    int Position
) : StudyState;

public sealed record Answering(
    Exam Exam,
    ImmutableDictionary<string, Answer> Answers,
    int Position,
    DateTimeOffset EndsAt
) : Taking(Exam, Answers, Position);

public sealed record Practicing(
    Exam Exam,
    ImmutableDictionary<string, Answer> Answers,
    int Position
) : Taking(Exam, Answers, Position);

public sealed record Grading(
    Exam Exam,
    ImmutableDictionary<string, Answer> Answers,
    ExamMode Mode
) : StudyState;

public sealed record Reviewing(
    Exam Exam,
    ImmutableDictionary<string, Answer> Answers,
    ExamMode Mode,
    ImmutableArray<EssayGrade> Grades
) : StudyState
{
    public ExamResult Result => ExamResult.Of(Exam, Answers, Grades);
}

public sealed record ChoosingCards : StudyState;

public sealed record GeneratingCards(
    Subject Subject,
    int Attempt,
    ImmutableArray<string>? Topics = null
) : StudyState;

public sealed record StudyingCards(
    Subject Subject,
    ImmutableList<Card> Queue,
    bool IsRevealed,
    int Learned
) : StudyState;
