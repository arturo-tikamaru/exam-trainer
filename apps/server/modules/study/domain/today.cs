namespace ExamTrainer.Study.Domain;

public sealed record ExamSuggestion(Subject Subject, TopicOption? Topic);

public sealed record Today(ExamSuggestion? Exam, IReadOnlyList<DeckSummary> Decks);
