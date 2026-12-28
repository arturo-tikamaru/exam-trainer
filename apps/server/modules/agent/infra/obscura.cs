using System.ComponentModel;
using System.Text.RegularExpressions;
using ExamTrainer.Agent.Domain;
using ExamTrainer.Core;

namespace ExamTrainer.Agent.Infra;

public sealed partial class Obscura(AppSettings settings) : IPageReader
{
    private const int MaxCharacters = 400_000;
    private const string PageSeconds = "20";
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromSeconds(30);

    public async Task<string?> ReadAsync(Uri address)
    {
        using var timeout = new CancellationTokenSource(ProcessTimeout);
        try
        {
            string[] arguments = ["fetch", address.AbsoluteUri, "--dump", "markdown", "--timeout", PageSeconds];
            var folder = Path.GetTempPath();
            var output = await ProcessRunner.RunAsync(settings.ObscuraPath, arguments, folder, "", timeout.Token);
            var text = Links().Replace(output.Printed, "$1");
            text = BlankLines().Replace(Spaces().Replace(text, " "), "\n\n").Trim();
            if (text.Length == 0)
                return null;
            return text.Length > MaxCharacters ? text[..MaxCharacters] : text;
        }
        catch (Exception error) when (error is Win32Exception or OperationCanceledException)
        {
            return null;
        }
    }

    [GeneratedRegex(@"!?\[([^\]]*)\]\([^)\s]*(?:\s[^)]*)?\)")]
    private static partial Regex Links();

    [GeneratedRegex(@"[^\S\n]+")]
    private static partial Regex Spaces();

    [GeneratedRegex(@"(?:\s*\n){3,}")]
    private static partial Regex BlankLines();
}
