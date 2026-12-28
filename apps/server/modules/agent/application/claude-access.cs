namespace ExamTrainer.Agent.Application;

public sealed record ClaudeAccess
{
    public const string ReadPageTool = "mcp__web__read_page";

    private static readonly string[] ReadFiles = ["Read", "Glob", "Grep"];

    private ClaudeAccess(IReadOnlyList<string> tools, string? extraFolder, string? pagesFolder) =>
        (Tools, ExtraFolder, PagesFolder) = (tools, extraFolder, pagesFolder);

    public static ClaudeAccess None { get; } = new([], null, null);

    public IReadOnlyList<string> Tools { get; }

    public string? ExtraFolder { get; }

    public string? PagesFolder { get; }

    public static ClaudeAccess ToFiles(string? extraFolder = null) => new(ReadFiles, extraFolder, null);

    public static ClaudeAccess ToFilesAndWeb(string pagesFolder, string? extraFolder = null) =>
        new([.. ReadFiles, "WebSearch", ReadPageTool], extraFolder, pagesFolder);
}
