using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public static class NoteFiles
{
    public static Dictionary<string, string> ImagesIn(string folder)
    {
        var images = Path.Combine(folder, "images");
        return Directory.Exists(images)
            ? Directory.EnumerateFiles(images, "*.jpg").ToDictionary(path => Path.GetFileName(path))
            : [];
    }

    public static ImmutableArray<NotePart> SplitAll(string folder, IReadOnlyList<Topic> topics) =>
        Directory.Exists(folder)
            ?
            [
                .. Directory
                    .EnumerateFiles(folder, "*.txt")
                    .Order()
                    .SelectMany(path => NoteParts.Split(Path.GetFileName(path), File.ReadAllText(path), topics)),
            ]
            : [];

    public static ImmutableArray<Topic> ReadTopics(string folder)
    {
        var path = Path.Combine(folder, "topics.json");
        return File.Exists(path)
            ? JsonSerializer.Deserialize(File.ReadAllText(path), JsonContext.Default.ImmutableArrayTopic)
            : [];
    }

    public static Practice ReadPractice(string folder) =>
        new(
            ReadByImage(Path.Combine(folder, "sketches.json"), JsonContext.Default.ImmutableDictionaryStringSketch),
            ReadByImage(Path.Combine(folder, "diagrams.json"), JsonContext.Default.ImmutableDictionaryStringDiagram)
        );

    public static string ReadAll(string folder) =>
        Directory.Exists(folder)
            ? string.Join('\n', Directory.EnumerateFiles(folder, "*.txt").Select(File.ReadAllText).Select(Quotes.Simplify))
            : "";

    private static ImmutableDictionary<string, T> ReadByImage<T>(
        string path,
        JsonTypeInfo<ImmutableDictionary<string, T>> type
    ) =>
        File.Exists(path) && JsonSerializer.Deserialize(File.ReadAllText(path), type) is { } images
            ? images
            : ImmutableDictionary<string, T>.Empty;
}
