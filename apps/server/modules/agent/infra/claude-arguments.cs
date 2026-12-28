using System.Text.Json;
using ExamTrainer.Agent.Application;
using ExamTrainer.Core;

namespace ExamTrainer.Agent.Infra;

public sealed record WebServer(string Command, string[] Args, Dictionary<string, string> Env);

public sealed record McpConfig(Dictionary<string, WebServer> McpServers);

public static class ClaudeArguments
{
    public const string WebToolsCommand = "web-tools";
    private const string OnlyOwnFolders = """{"permissions":{"blockReadsOutsideWorkingDirectories":true}}""";
    private static readonly string[] OpusFirst = ["--model", "opus", "--fallback-model", "sonnet"];
    private static readonly string[] OnlySonnet = ["--model", "sonnet"];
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

    public static IReadOnlyList<string> Build(
        ClaudeModel model,
        string rules,
        string schema,
        ClaudeAccess access,
        AppSettings settings
    )
    {
        var builtIn = access.Tools.Where(tool => !tool.StartsWith("mcp__", StringComparison.Ordinal));
        List<string> arguments =
        [
            .. Locked,
            .. model == ClaudeModel.Opus ? OpusFirst : OnlySonnet,
            .. new[] { "--system-prompt", rules },
            .. new[] { "--json-schema", schema.ReplaceLineEndings("") },
            .. new[] { "--tools", string.Join(',', builtIn) },
        ];
        if (access.Tools.Count > 0)
            arguments.AddRange(["--allowedTools", string.Join(',', access.Tools)]);
        if (access.ExtraFolder is { } folder)
            arguments.AddRange(["--add-dir", folder]);
        if (access.PagesFolder is { } pagesFolder)
            arguments.AddRange(["--mcp-config", WebToolsConfig(settings, pagesFolder)]);
        return arguments;
    }

    private static string WebToolsConfig(AppSettings settings, string pagesFolder)
    {
        var command = Environment.ProcessPath ?? throw new InvalidOperationException("No path");
        var environment = new Dictionary<string, string>
        {
            ["STUDY_DIR"] = settings.StudyFolder,
            ["OBSCURA_PATH"] = settings.ObscuraPath,
            ["CLAUDE_PATH"] = settings.ClaudePath,
            [ReadPages.FolderVariable] = pagesFolder,
        };
        var server = new WebServer(command, [WebToolsCommand], environment);
        return JsonSerializer.Serialize(new(new() { ["web"] = server }), JsonContext.Default.McpConfig);
    }
}
