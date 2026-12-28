using System.Collections.Immutable;
using System.Text.Json;
using ExamTrainer.Claude;
using ExamTrainer.Domain;
using ExamTrainer.Logging;

namespace ExamTrainer.Web;

public sealed record PageFinding(string Statement, string Quote);

public sealed record PageNotes(ImmutableArray<PageFinding> Findings);

public sealed class PageDesk(AppSettings settings, ReadPages pages, ActivityLog log)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(2);

    public async Task<string> AskAsync(string address, string question, CancellationToken cancellation)
    {
        if (PageAddress.Parse(address) is not { } uri)
            return "Solo se pueden leer páginas públicas que empiecen por https://";
        if (await PageReader.ReadAsync(uri, settings.ObscuraPath) is not { } text)
        {
            log.Error("page", $"{uri}: empty or unreachable, asked: {question}");
            return "La página está vacía o no se ha podido abrir. Prueba con otra.";
        }
        log.Note("page", $"{uri}: {text.Length} characters, asked: {question}");
        pages.Add(uri, text);
        try
        {
            var notes = await new ClaudeProcess(log).AskAsync(
                new ClaudeCall<PageNotes>(
                    "PageReading",
                    settings.ClaudePath,
                    ClaudeArguments.ForPage,
                    pages.Folder,
                    PagePrompts.For(question, text),
                    JsonContext.Default.PageNotes,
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
