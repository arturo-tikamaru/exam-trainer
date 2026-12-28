using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ExamTrainer.Agent.Application;
using ExamTrainer.Agent.Domain;
using ExamTrainer.Core;

namespace ExamTrainer.Agent.Infra;

public sealed partial class ReadPages(string folder) : IReadPages
{
    public const string FolderVariable = "READ_PAGES_DIR";

    public string Folder => folder;

    public static ReadPages Create() => new(Directory.CreateTempSubdirectory("exam-trainer-pages-").FullName);

    public void Add(Uri address, string text) => File.WriteAllText(FileOf(address), text);

    public WebFinding? Confirm(WebFinding finding)
    {
        if (PageAddress.Parse(finding.Url) is not { } address || !File.Exists(FileOf(address)))
            return null;
        var text = File.ReadAllText(FileOf(address));
        return Quotes.IsIn(Quotes.Simplify(text), finding.Quote)
            ? finding with { Section = SectionOf(text, finding.Quote) }
            : null;
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);

    private string FileOf(Uri address)
    {
        var page = address.GetLeftPart(UriPartial.Query);
        return Path.Combine(folder, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(page))));
    }

    private static string? SectionOf(string text, string quote)
    {
        var headings = Headings().Matches(text);
        for (var index = 0; index < headings.Count; index++)
        {
            var start = headings[index].Index;
            var end = index + 1 < headings.Count ? headings[index + 1].Index : text.Length;
            if (Quotes.IsIn(Quotes.Simplify(text[start..end]), quote))
                return headings[index].Groups[1].Value.Replace("*", "", StringComparison.Ordinal).Trim();
        }
        return null;
    }

    [GeneratedRegex(@"^#{1,6}[ ]+(\S.*)$", RegexOptions.Multiline)]
    private static partial Regex Headings();
}
