using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonConverter(typeof(AnswerConverter))]
public sealed record Answer(
    int? Choice,
    string? Essay,
    ImmutableDictionary<string, Stroke>? Marks = null
)
{
    public bool HasText => !string.IsNullOrWhiteSpace(Essay);
}

public sealed record MarkedAnswer(string Essay, ImmutableDictionary<string, Stroke> Marks);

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
            JsonTokenType.StartObject => ReadMarked(ref reader),
            _ => throw new JsonException("An answer is an option number, a text or a marked photo"),
        };

    public override void Write(Utf8JsonWriter writer, Answer value, JsonSerializerOptions options)
    {
        if (value.Choice is { } choice)
            writer.WriteNumberValue(choice);
        else if (value.Marks is { } marks)
            JsonSerializer.Serialize(
                writer,
                new MarkedAnswer(value.Essay ?? "", marks),
                JsonContext.Default.MarkedAnswer
            );
        else
            writer.WriteStringValue(value.Essay);
    }

    private static Answer ReadMarked(ref Utf8JsonReader reader)
    {
        var marked = JsonSerializer.Deserialize(ref reader, JsonContext.Default.MarkedAnswer)!;
        return new(null, marked.Essay, marked.Marks);
    }
}
