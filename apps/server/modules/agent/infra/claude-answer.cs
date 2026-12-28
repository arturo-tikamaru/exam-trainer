using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using ExamTrainer.Agent.Application;
using ExamTrainer.Core;

namespace ExamTrainer.Agent.Infra;

public sealed record ClaudeOutput(
    [property: JsonPropertyName("is_error")] bool IsError,
    string? Result = null,
    [property: JsonPropertyName("structured_output")] JsonElement? StructuredOutput = null
);

public static class ClaudeAnswer
{
    public static T Parse<T>(ProcessOutput output, JsonTypeInfo<T> type)
    {
        var (isError, result, draft) = ParseOutput(output);
        if (isError)
            throw ClaudeException.Explain(result ?? output.Complaints);
        try
        {
            if (draft is { } json && json.Deserialize(type) is T parsed)
                return parsed;
        }
        catch (JsonException error)
        {
            throw new ClaudeException(FailureReason.InvalidDraft, error.Message, "Try again");
        }
        throw new ClaudeException(FailureReason.InvalidDraft, "Claude sent no draft", "Try again");
    }

    private static ClaudeOutput ParseOutput(ProcessOutput output)
    {
        var last = output.Printed.Split('\n').LastOrDefault(line => !string.IsNullOrWhiteSpace(line)) ?? "";
        try
        {
            if (last.Length > 0 && JsonSerializer.Deserialize(last, JsonContext.Default.ClaudeOutput) is { } parsed)
                return parsed;
        }
        catch (JsonException)
        {
            throw ClaudeException.Explain(last + output.Complaints);
        }
        throw ClaudeException.Explain(output.Complaints);
    }
}
