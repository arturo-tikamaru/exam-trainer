using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonConverter(typeof(AnswerConverter))]
public sealed record Answer(int? Choice, string? Essay);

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
            _ => throw new JsonException("An answer is an option number or a text"),
        };

    public override void Write(Utf8JsonWriter writer, Answer value, JsonSerializerOptions options)
    {
        if (value.Choice is { } choice)
            writer.WriteNumberValue(choice);
        else
            writer.WriteStringValue(value.Essay);
    }
}
