using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed record Content(string Prompt, ImmutableArray<string> Answers);

public sealed record ContentChange(Content Before, Content After);

public sealed record TicketMessage(
    bool IsFromStudent,
    string Text,
    Source? Evidence = null,
    ContentChange? Change = null
);

public sealed record Ticket(
    string Id,
    DateTimeOffset OpenedAt,
    DateTimeOffset? ClosedAt,
    Subject Subject,
    string TargetId,
    string Title,
    ImmutableArray<TicketMessage> Messages
);
