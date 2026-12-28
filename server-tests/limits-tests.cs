using ExamTrainer.Claude;
using ExamTrainer.Domain;
using ExamTrainer.Web;
using FsCheck.Xunit;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace ExamTrainer.Tests;

public class LimitsTests
{
    private const string Host = "127.0.0.1:5318";
    private static readonly AppSettings Settings = new("study", "obscura", "claude", 5318, new("https://example.com/"), "");

    [Theory]
    [InlineData("file:///etc/hosts")]
    [InlineData("http://example.com/")]
    [InlineData("https://127.0.0.1/")]
    [InlineData("https://[::1]/")]
    [InlineData("https://2130706433/")]
    [InlineData("https://0x7f.1/")]
    [InlineData("https://127.1/")]
    [InlineData("https://localhost/")]
    [InlineData("https://router.local/")]
    [InlineData("https://user:pass@example.com/")]
    [InlineData("https://example.com:8443/")]
    [InlineData("data:text/html,hola")]
    [InlineData("--allow-private-network")]
    [InlineData("")]
    public void Unsafe_addresses_are_rejected(string address) =>
        Assert.Null(PageAddress.Parse(address));

    [Fact]
    public void Public_pages_are_accepted() =>
        Assert.NotNull(PageAddress.Parse("https://es.wikipedia.org/wiki/Odontoceti"));

    [Property]
    public void Only_https_ever_passes(string? address) =>
        Assert.Equal("https", PageAddress.Parse(address ?? "")?.Scheme ?? "https");

    [Fact]
    public void The_page_reader_has_no_tools_at_all()
    {
        var arguments = ClaudeArguments.ForPage.ToList();
        Assert.Equal("", arguments[arguments.IndexOf("--tools") + 1]);
        Assert.Contains("--restricted", arguments);
        Assert.Contains("--strict-mcp-config", arguments);
        Assert.DoesNotContain("--mcp-config", arguments);
        Assert.DoesNotContain("--add-dir", arguments);
    }

    [Fact]
    public void Claude_never_gets_a_tool_that_writes_or_runs()
    {
        string[] allowed = ["Read", "Glob", "Grep", "WebSearch", ClaudeCapability.ReadPageTool];
        var capabilities = Samples
            .Events.SelectMany(first => Samples.Events.Select(second => Samples.Run(first, second)))
            .Select(ClaudeCapability.For)
            .OfType<ClaudeCapability>()
            .ToList();
        Assert.NotEmpty(capabilities);
        foreach (var capability in capabilities)
        {
            var arguments = ClaudeArguments.Build(capability, Subject.CetaceanBiology, "{}", Settings);
            Assert.Subset(allowed.ToHashSet(), capability.Tools.ToHashSet());
            Assert.Contains("opus", arguments);
            Assert.Contains("--restricted", arguments);
            Assert.Contains("--strict-mcp-config", arguments);
            Assert.Equal("dontAsk", arguments[arguments.ToList().IndexOf("--permission-mode") + 1]);
        }
    }

    [Theory]
    [InlineData(Host, $"http://{Host}", "application/json", true)]
    [InlineData("evil.example", "http://evil.example", "application/json", false)]
    [InlineData(Host, "https://evil.example", "application/json", false)]
    [InlineData(Host, null, "application/json", false)]
    [InlineData(Host, $"http://{Host}", "text/plain", false)]
    public void Other_sites_cannot_send_requests(string host, string? origin, string type, bool ok)
    {
        var request = new DefaultHttpContext().Request;
        (request.Method, request.Host, request.ContentType) = ("POST", new HostString(host), type);
        request.Headers.Origin = origin;
        Assert.Equal(ok, TrustedRequests.IsTrusted(request, [Host]));
    }
}
