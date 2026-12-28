using System.Collections.Immutable;

namespace ExamTrainer.Agent.Domain;

public sealed record PageFinding(string Statement, string Quote);

public sealed record PageNotes(ImmutableArray<PageFinding> Findings);
