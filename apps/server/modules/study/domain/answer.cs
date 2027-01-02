using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonConverter(typeof(AnswerConverter))]
public sealed record Answer(
    int? Choice,
    string? Essay,
    ImmutableDictionary<string, Stroke>? Marks = null,
    ImmutableDictionary<string, string>? Labels = null
)
{
    public bool HasText => !string.IsNullOrWhiteSpace(Essay);
}

public sealed record PracticalAnswer(string Essay)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableDictionary<string, Stroke>? Marks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableDictionary<string, string>? Labels { get; init; }
}

public sealed class AnswerConverter : JsonConverter<Answer>
{
    public override Answer Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) =>
        reader.TokenType switch
        {
            JsonTokenType.Number => new Answer(reader.GetInt32(), null),
            JsonTokenType.String => new Answer(null, reader.GetString()),
            JsonTokenType.StartObject => ReadPractical(ref reader),
            _ => throw new JsonException("An answer is an option number, a text or a practical answer"),
        };

    public override void Write(Utf8JsonWriter writer, Answer value, JsonSerializerOptions options)
    {
        if (value.Choice is { } choice)
            writer.WriteNumberValue(choice);
        else if (value.Marks is not null || value.Labels is not null)
            JsonSerializer.Serialize(
                writer,
                new PracticalAnswer(value.Essay ?? "") { Marks = value.Marks, Labels = value.Labels },
                JsonContext.Default.PracticalAnswer
            );
        else
            writer.WriteStringValue(value.Essay);
    }

    private static Answer ReadPractical(ref Utf8JsonReader reader)
    {
        var answer = JsonSerializer.Deserialize(ref reader, JsonContext.Default.PracticalAnswer)!;
        return new(null, answer.Essay, answer.Marks, answer.Labels);
    }
}
