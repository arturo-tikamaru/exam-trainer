using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ExamTrainer.Core.Logging;

public static class LogText
{
    private const int MaxText = 20_000;
    private static readonly JsonWriterOptions Readable = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static JsonNode Shorten(JsonNode node) =>
        node switch
        {
            JsonObject fields => new JsonObject(
                fields.Select(field => KeyValuePair.Create(field.Key, field.Value is null ? null : Shorten(field.Value)))
            ),
            JsonArray items => new JsonArray([.. items.Select(item => item is null ? null : Shorten(item))]),
            JsonValue value when value.TryGetValue<string>(out var text) => JsonValue.Create(Shorten(text)),
            _ => node.DeepClone(),
        };

    private static string Shorten(string text)
    {
        if (text.Length <= MaxText)
            return text;
        var omitted = $"[{text.Length - MaxText} letras omitidas]";
        return text.Contains(' ') ? $"{text[..(MaxText / 2)]}\n{omitted}\n{text[^(MaxText / 2)..]}" : omitted;
    }

    public static string Write(JsonNode node)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, Readable))
            node.WriteTo(writer);
        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
