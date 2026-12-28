using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ExamTrainer.Claude;

namespace ExamTrainer.Logging;

public sealed partial class Anonymous(string userName)
{
    private const string Student = "estudiante";
    private static readonly HashSet<string> EventFields =
    [
        .. new[] { "type", "subtype", "task", "prompt", "arguments", "text", "timestamp", "message" },
        .. new[] { "claude_code_version", "model", "tools", "mcp_servers", "parent_tool_use_id" },
        .. new[] { "is_error", "api_error_status", "stop_reason", "result", "structured_output" },
        .. new[] { "num_turns", "duration_ms", "total_cost_usd", "usage", "modelUsage", "permission_denials" },
    ];
    private static readonly HashSet<string> MessageFields = ["role", "model", "content", "usage", "stop_reason"];
    private static readonly HashSet<string> EventTypes = ["request", "system", "assistant", "user", "result", "text"];
    private readonly Regex name = new($@"\b{Regex.Escape(userName)}\b", RegexOptions.IgnoreCase);

    public string CleanText(string text) => name.Replace(UserFolder().Replace(text, "~"), Student);

    public string CleanConversation(string lines) =>
        CleanText(string.Concat(lines.Split('\n').Select(Parse).OfType<JsonObject>().Select(Write)));

    private static string Write(JsonObject line)
    {
        var kept = Keep(line, EventFields);
        if (kept["message"] is JsonObject message)
        {
            var clean = Keep(message, MessageFields);
            foreach (var part in (clean["content"] as JsonArray ?? []).OfType<JsonObject>())
                part.Remove("signature");
            kept["message"] = clean;
        }
        return LogText.Write(kept) + "\n";
    }

    private static JsonObject Keep(JsonObject source, HashSet<string> fields) =>
        new(
            source
                .Where(field => fields.Contains(field.Key))
                .Select(field => KeyValuePair.Create(field.Key, field.Value?.DeepClone()))
        );

    private static JsonObject? Parse(string line)
    {
        try
        {
            return
                !string.IsNullOrWhiteSpace(line)
                && JsonNode.Parse(line) is JsonObject parsed
                && parsed["type"] is JsonValue type
                && EventTypes.Contains(type.ToString())
                ? parsed
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    [GeneratedRegex("""(?:[A-Za-z]:)?(?:\\+|/)Users(?:\\+|/)[^\\/"\s]+""", RegexOptions.IgnoreCase)]
    private static partial Regex UserFolder();
}
