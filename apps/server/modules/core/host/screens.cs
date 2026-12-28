using System.Reflection;

namespace ExamTrainer.Core.Host;

public static class Screens
{
    private const string Home = "index.html";

    public static IResult Find(string? path)
    {
        var file = string.IsNullOrEmpty(path) ? Home : path;
        var type = Path.GetExtension(file) switch
        {
            ".css" => "text/css; charset=utf-8",
            ".html" => "text/html; charset=utf-8",
            ".js" => "text/javascript; charset=utf-8",
            ".woff2" => "font/woff2",
            _ => null,
        };
        var content = Assembly.GetExecutingAssembly().GetManifestResourceStream($"/{file}");
        return type is null || content is null ? Results.NotFound() : Results.Stream(content, type);
    }
}
