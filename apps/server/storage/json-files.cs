using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace ExamTrainer.Storage;

public static class JsonFiles
{
    private const int MoveAttempts = 8;
    private static readonly TimeSpan Pause = TimeSpan.FromMilliseconds(40);

    public static T? Read<T>(string path, JsonTypeInfo<T> type)
        where T : class
    {
        if (!File.Exists(path))
            return null;
        try
        {
            using var stream = File.OpenRead(path);
            return JsonSerializer.Deserialize(stream, type);
        }
        catch (JsonException)
        {
            File.Move(path, $"{path}.damaged", overwrite: true);
            return null;
        }
    }

    public static void Write<T>(string path, T value, JsonTypeInfo<T> type)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
        var draft = $"{path}.tmp";
        File.WriteAllBytes(draft, JsonSerializer.SerializeToUtf8Bytes(value, type));
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                File.Move(draft, path, overwrite: true);
                return;
            }
            catch (Exception error)
                when (error is IOException or UnauthorizedAccessException && attempt < MoveAttempts)
            {
                Thread.Sleep(Pause);
            }
        }
    }
}
