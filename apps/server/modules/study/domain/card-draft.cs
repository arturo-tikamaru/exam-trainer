namespace ExamTrainer.Study.Domain;

public sealed record CardDraft(string Front, string Back, Source Source, string? Image = null);
