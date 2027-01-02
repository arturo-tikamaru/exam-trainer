using ExamTrainer.Agent.Domain;
using ExamTrainer.Core;
using ExamTrainer.Core.Host;
using FsCheck.Xunit;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace ExamTrainer.Tests;

public class LimitsTests
{
    private const string Host = "127.0.0.1:5318";
    private static readonly AppSettings Settings = new("study", "obscura", "claude", 5318, new("https://example.com/"));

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

    [Theory]
    [InlineData(Host, $"http://{Host}", "application/json", true)]
    [InlineData("evil.example", "http://evil.example", "application/json", false)]
    [InlineData(Host, "https://evil.example", "application/json", false)]
    [InlineData(Host, null, "application/json", false)]
    [InlineData(Host, $"http://{Host}", "text/plain", false)]
    [InlineData(Host, $"http://{Host}", "application/zip", true)]
    [InlineData("evil.example", "http://evil.example", "application/zip", false)]
    public void Other_sites_cannot_send_requests(string host, string? origin, string type, bool ok)
    {
        var request = new DefaultHttpContext().Request;
        (request.Method, request.Host, request.ContentType) = ("POST", new HostString(host), type);
        request.Headers.Origin = origin;
        Assert.Equal(ok, TrustedRequests.IsTrusted(request, [Host]));
    }
}
