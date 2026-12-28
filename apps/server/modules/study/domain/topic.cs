using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed record TopicStart(string File, string? Line = null);

public sealed record Topic(
    string Id,
    string Title,
    ImmutableArray<TopicStart> Starts,
    string? Warning = null
);

public sealed record TopicOption(string Id, string Title, string? Warning);

public sealed record TopicChoice(
    Subject Subject,
    IReadOnlyList<TopicOption> Options,
    IReadOnlyList<string> Chosen
);
