namespace ExamTrainer.Study.Domain;

public sealed record ClaudeCapability(bool CanReadPastExams, bool CanReadWeb)
{
    public static ClaudeCapability? For(StudyState state) =>
        state switch
        {
            Generating or GeneratingCards => new(true, false),
            Practicing or Grading or CheckingReport => new(false, false),
            Reviewing => new(true, true),
            _ => null,
        };
}
