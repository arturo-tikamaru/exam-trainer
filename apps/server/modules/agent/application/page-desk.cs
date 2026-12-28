using System.Collections.Immutable;
using System.Text.Json;
using ExamTrainer.Agent.Domain;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;

namespace ExamTrainer.Agent.Application;

public sealed class PageDesk(IClaude claude, IPageReader reader, IReadPages pages, ActivityLog log)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(2);

    public async Task<string> AskAsync(string address, string question, CancellationToken cancellation)
    {
        if (PageAddress.Parse(address) is not { } uri)
            return "Solo se pueden leer páginas públicas que empiecen por https://";
        if (await reader.ReadAsync(uri) is not { } text)
        {
            log.Error("page", $"{uri}: empty or unreachable, asked: {question}");
            return "La página está vacía o no se ha podido abrir. Prueba con otra.";
        }
        log.Note("page", $"{uri}: {text.Length} characters, asked: {question}");
        pages.Add(uri, text);
        try
        {
            var notes = await claude.AskAsync(
                new ClaudeRequest<PageNotes>(
                    "PageReading",
                    ClaudeModel.Sonnet,
                    PagePrompts.Rules,
                    PagePrompts.For(question, text),
                    PagePrompts.Schema,
                    JsonContext.Default.PageNotes,
                    pages.Folder,
                    ClaudeAccess.None,
                    Timeout
                ),
                cancellation
            );
            ImmutableArray<WebFinding> confirmed =
            [
                .. notes
                    .Findings.Select(found => pages.Confirm(new(found.Statement, address, found.Quote)))
                    .OfType<WebFinding>(),
            ];
            return confirmed.IsEmpty
                ? "Esta página no contesta a la pregunta. Prueba con otra."
                : JsonSerializer.Serialize(confirmed, JsonContext.Default.ImmutableArrayWebFinding);
        }
        catch (ClaudeException error)
        {
            return $"No se ha podido leer la página: {error.Code}. Prueba con otra.";
        }
    }
}
