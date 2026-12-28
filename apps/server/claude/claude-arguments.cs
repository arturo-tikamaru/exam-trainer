using System.Text.Json;
using ExamTrainer.Domain;
using ExamTrainer.Web;

namespace ExamTrainer.Claude;

public sealed record McpServer(string Command, string[] Args, Dictionary<string, string> Env);

public sealed record McpConfig(Dictionary<string, McpServer> McpServers);

public static class ClaudeArguments
{
    public const string WebToolsCommand = "web-tools";
    private const string OnlyOwnFolders = """{"permissions":{"blockReadsOutsideWorkingDirectories":true}}""";
    private static readonly string[] Locked =
    [
        "--print",
        "--restricted",
        "--strict-mcp-config",
        "--disable-slash-commands",
        "--no-session-persistence",
        .. new[] { "--permission-mode", "dontAsk", "--permission-prompts", "none" },
        .. new[] { "--settings", OnlyOwnFolders, "--output-format", "stream-json", "--verbose" },
    ];

    public static IReadOnlyList<string> ForPage { get; } =
    [
        .. Locked,
        .. new[] { "--model", "sonnet", "--tools", "" },
        .. new[] { "--system-prompt", PagePrompts.Rules },
        .. new[] { "--json-schema", OutputSchemas.PageNotes.ReplaceLineEndings("") },
    ];

    public static IReadOnlyList<string> Build(
        ClaudeCapability capability,
        Subject subject,
        string schema,
        AppSettings settings,
        string? pagesFolder = null
    )
    {
        var builtIn = capability.Tools.Where(tool => !tool.StartsWith("mcp__", StringComparison.Ordinal));
        List<string> arguments =
        [
            .. Locked,
            .. new[] { "--model", "opus", "--fallback-model", "sonnet" },
            .. new[] { "--system-prompt", Prompts.Rules },
            .. new[] { "--json-schema", schema.ReplaceLineEndings("") },
            .. new[] { "--tools", string.Join(',', builtIn) },
            .. new[] { "--allowedTools", string.Join(',', capability.Tools) },
        ];
        if (capability.CanReadPastExams)
            arguments.AddRange(["--add-dir", settings.PastExamsOf(subject)]);
        if (capability.Tools.Contains(ClaudeCapability.ReadPageTool))
            arguments.AddRange(["--mcp-config", WebToolsConfig(settings, pagesFolder)]);
        return arguments;
    }

    private static string WebToolsConfig(AppSettings settings, string? pagesFolder)
    {
        var command = Environment.ProcessPath ?? throw new InvalidOperationException("No path");
        var environment = new Dictionary<string, string>
        {
            ["STUDY_DIR"] = settings.StudyFolder,
            ["OBSCURA_PATH"] = settings.ObscuraPath,
            ["CLAUDE_PATH"] = settings.ClaudePath,
            [ReadPages.FolderVariable] = pagesFolder ?? "",
        };
        var server = new McpServer(command, [WebToolsCommand], environment);
        return JsonSerializer.Serialize(new(new() { ["web"] = server }), JsonContext.Default.McpConfig);
    }
}
