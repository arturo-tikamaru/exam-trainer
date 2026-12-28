using System.Text.Json;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace ExamTrainer.Web;

public static class WebTools
{
    private const string ToolName = "read_page";
    private const string InputSchema = """
        {"type":"object","required":["url","question"],"properties":{
        "url":{"type":"string","description":"Dirección completa, con https://"},
        "question":{"type":"string","description":"Qué quieres saber de esa página, en una frase concreta"}}}
        """;

    public static async Task RunAsync(AppSettings settings)
    {
        var pages = new ReadPages(
            Environment.GetEnvironmentVariable(ReadPages.FolderVariable)
                ?? throw new InvalidOperationException($"Set {ReadPages.FolderVariable}")
        );
        var desk = new PageDesk(settings, pages, new(settings, TimeProvider.System));
        var tool = new Tool
        {
            Name = ToolName,
            Description = "Lee entera una página web pública y devuelve los datos que contestan a tu pregunta, cada uno con la frase de la página que lo demuestra.",
            InputSchema = JsonDocument.Parse(InputSchema).RootElement,
            Annotations = new() { ReadOnlyHint = true },
        };
        var options = new McpServerOptions
        {
            ServerInfo = new() { Name = "web", Version = "1.0.0" },
            Handlers = new()
            {
                ListToolsHandler = (_, _) => ValueTask.FromResult(new ListToolsResult { Tools = [tool] }),
                CallToolHandler = async (request, cancellation) =>
                {
                    var given = request.Params?.Arguments;
                    var text = await desk.AskAsync(Read(given, "url"), Read(given, "question"), cancellation);
                    return new CallToolResult { Content = [new TextContentBlock { Text = text }] };
                },
            },
        };
        await using var server = McpServer.Create(new StdioServerTransport("web"), options);
        await server.RunAsync();
    }

    private static string Read(IDictionary<string, JsonElement>? given, string name) =>
        given?.TryGetValue(name, out var value) == true ? value.ToString() : "";
}
