using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ExamTrainer.Core.Logging;

public sealed record CallSummary(
    string ClaudeVersion,
    ImmutableArray<string> Models,
    long InputTokens,
    long OutputTokens,
    double CostUsd,
    int Turns,
    ImmutableArray<string> Steps
);

public sealed class Transcript(string task, IEnumerable<string> arguments, string prompt, string printed)
{
    private const int MaxStep = 300;
    private readonly ImmutableArray<JsonNode> events = [.. printed.Split('\n').Select(Parse).OfType<JsonNode>()];

    public string Text
    {
        get
        {
            var request = new JsonObject
            {
                ["type"] = "request",
                ["task"] = task,
                ["prompt"] = prompt,
                ["arguments"] = new JsonArray([.. arguments.Select(argument => JsonValue.Create(argument))]),
            };
            return string.Concat(events.Prepend(request).Select(line => LogText.Write(LogText.Shorten(line)) + "\n"));
        }
    }

    public CallSummary? Summary
    {
        get
        {
            var start = events.FirstOrDefault(line => TextOf(line["subtype"]) == "init");
            var end = events.LastOrDefault(line => TextOf(line["type"]) == "result");
            if (start is null && end is null)
                return null;
            var usage = end?["modelUsage"] as JsonObject ?? [];
            long Sum(string name) => usage.Sum(model => (long)NumberOf(model.Value?[name]));
            return new(
                TextOf(start?["claude_code_version"]),
                usage.Count > 0 ? [.. usage.Select(model => model.Key)] : [TextOf(start?["model"])],
                Sum("inputTokens") + Sum("cacheReadInputTokens") + Sum("cacheCreationInputTokens"),
                Sum("outputTokens"),
                NumberOf(end?["total_cost_usd"]),
                (int)NumberOf(end?["num_turns"]),
                [.. events.SelectMany(StepsOf)]
            );
        }
    }

    private static IEnumerable<string> StepsOf(JsonNode line) =>
        TextOf(line["type"]) == "assistant" && line["message"]?["content"] is JsonArray content
            ? content
                .OfType<JsonNode>()
                .Where(part => TextOf(part["type"]) == "tool_use")
                .Select(part => $"{TextOf(part["name"])} {LogText.Write(part["input"] ?? new JsonObject())}")
                .Select(step => step.Length > MaxStep ? step[..MaxStep] : step)
            : [];

    private static JsonNode? Parse(string line)
    {
        try
        {
            return string.IsNullOrWhiteSpace(line) ? null : JsonNode.Parse(line) as JsonObject;
        }
        catch (JsonException)
        {
            return new JsonObject { ["type"] = "text", ["text"] = line };
        }
    }

    private static string TextOf(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : "";

    private static double NumberOf(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<double>(out var number) ? number : 0;
}
