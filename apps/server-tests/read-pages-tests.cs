using System.Text.Json;
using ExamTrainer.Agent.Infra;
using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class ReadPagesTests : IDisposable
{
    private const string Address = "https://www.miteco.gob.es/costas";
    private const string Quote = "La servidumbre de protección mide 100 metros";
    private readonly ReadPages pages = ReadPages.Create();

    public ReadPagesTests() =>
        pages.Add(new(Address), "# Costas\nHola.\n## **Artículo 23**\nLa servidumbre de protección mide **100 metros** tierra adentro.\n## Otro\nFin.");

    public void Dispose() => pages.Dispose();

    [Theory]
    [InlineData(Address, Quote, true)]
    [InlineData(Address + "#zonas", Quote, true)]
    [InlineData(Address, "La servidumbre de protección mide 200 metros", false)]
    [InlineData(Address, "100 metros", false)]
    [InlineData("https://www.miteco.gob.es/otra", Quote, false)]
    [InlineData("file:///etc/hosts", Quote, false)]
    [InlineData("", "", false)]
    public void Only_quotes_from_pages_that_were_read_count(string address, string quote, bool expected) =>
        Assert.Equal(expected, pages.Confirm(new("Son 100 metros.", address, quote)) is not null);

    [Fact]
    public void The_section_comes_from_the_page() =>
        Assert.Equal("Artículo 23", pages.Confirm(new("Son 100 metros.", Address, Quote))?.Section);

    [Fact]
    public void Unconfirmed_findings_are_replaced_by_a_warning()
    {
        var reply = new Reply(["Según tus apuntes…"], []) { Web = [new("Son 200.", Address, "son 200 metros exactos")] };
        var shown = reply.Checked(_ => true, pages.Confirm);
        Assert.Empty(shown.Web);
        Assert.Equal(Reply.NothingConfirmed, shown.Paragraphs[^1]);
    }

    [Fact]
    public void Confirmed_findings_stay_without_a_warning()
    {
        var reply = new Reply(["Según tus apuntes…"], [])
        {
            Web = [new("Son 100 metros.", Address, Quote), new("Son 200.", Address, "son 200 metros exactos")],
        };
        var shown = reply.Checked(_ => true, pages.Confirm);
        Assert.Single(shown.Web);
        Assert.Single(shown.Paragraphs);
    }

    [Fact]
    public void Old_saved_replies_still_open()
    {
        const string saved = """{"paragraphs":["Hola"],"sources":[],"links":["https://example.com/"]}""";
        Assert.Empty(JsonSerializer.Deserialize(saved, JsonContext.Default.Reply)!.Web);
    }
}
