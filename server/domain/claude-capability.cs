namespace ExamTrainer.Domain;

public sealed record ClaudeCapability(IReadOnlyList<string> Tools, bool CanReadPastExams)
{
    public const string ReadPageTool = "mcp__web__read_page";

    private static readonly string[] ReadFiles = ["Read", "Glob", "Grep"];

    public static ClaudeCapability? For(StudyState state) =>
        state switch
        {
            Generating or GeneratingCards => new(ReadFiles, true),
            Practicing or Grading or CheckingReport => new(ReadFiles, false),
            Reviewing => new([.. ReadFiles, "WebSearch", ReadPageTool], true),
            _ => null,
        };
}
