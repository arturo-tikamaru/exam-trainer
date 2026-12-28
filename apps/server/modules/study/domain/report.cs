using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<ReportOutcome>))]
public enum ReportOutcome
{
    [JsonStringEnumMemberName("fixed")] Fixed,
    [JsonStringEnumMemberName("correct")] Correct,
    [JsonStringEnumMemberName("asking")] Asking,
}

public sealed record Verdict(
    ReportOutcome Outcome,
    string Message,
    Source? Evidence = null,
    Question? Question = null,
    EssayGrade? Grade = null,
    Card? Card = null
);

public abstract record Reporting(StudyState Paused, DateTimeOffset PausedAt, Ticket? Ticket)
    : StudyState;

public sealed record WritingReport(StudyState Paused, DateTimeOffset PausedAt, Ticket? Ticket)
    : Reporting(Paused, PausedAt, Ticket);

public sealed record CheckingReport(
    StudyState Paused,
    DateTimeOffset PausedAt,
    Ticket Ticket,
    int Attempt
) : Reporting(Paused, PausedAt, Ticket)
{
    public new Ticket Ticket { get; init; } = Ticket;
}

public sealed record BrowsingTickets : StudyState;
