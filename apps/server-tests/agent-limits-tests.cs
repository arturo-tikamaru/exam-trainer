using ExamTrainer.Agent.Application;
using ExamTrainer.Agent.Infra;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class AgentLimitsTests : IDisposable
{
    private static readonly string[] OnlyRead = ["Read", "Glob", "Grep"];
    private static readonly string[] AlsoWeb = [.. OnlyRead, "WebSearch", ClaudeAccess.ReadPageTool];
    private readonly string folder = Directory.CreateTempSubdirectory("limits-").FullName;
    private readonly AppSettings settings;

    public AgentLimitsTests()
    {
        settings = new(folder, "obscura", "claude", 5318, new("https://example.com/"));
        foreach (var subject in Subjects.All)
            Directory.CreateDirectory(settings.NotesOf(subject));
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public void The_page_reader_has_no_tools_at_all()
    {
        var arguments = Build(ClaudeModel.Sonnet, ClaudeAccess.None);
        Assert.Equal("", arguments[arguments.IndexOf("--tools") + 1]);
        Assert.Contains("--restricted", arguments);
        Assert.Contains("--strict-mcp-config", arguments);
        Assert.DoesNotContain("--allowedTools", arguments);
        Assert.DoesNotContain("--mcp-config", arguments);
        Assert.DoesNotContain("--add-dir", arguments);
    }

    [Fact]
    public async Task Claude_never_gets_a_tool_that_writes_or_runs()
    {
        var states = Samples
            .Events.SelectMany(first => Samples.Events.Select(second => Samples.Run(first, second)))
            .Where(state => ClaudeCapability.For(state) is not null)
            .ToList();
        Assert.NotEmpty(states);
        foreach (var state in states)
        {
            var asked = await AskAsync(state);
            var arguments = Build(asked.Model, asked.Access);
            Assert.Equal(state is Reviewing ? AlsoWeb : OnlyRead, asked.Access.Tools);
            Assert.Equal(state is Reviewing, arguments.Contains("--mcp-config"));
            Assert.Contains("opus", arguments);
            Assert.Contains("--restricted", arguments);
            Assert.Contains("--strict-mcp-config", arguments);
            Assert.Equal("dontAsk", arguments[arguments.IndexOf("--permission-mode") + 1]);
        }
    }

    [Fact]
    public async Task Claude_is_off_while_nothing_is_asked() =>
        await Assert.ThrowsAsync<InvalidOperationException>(() => AskAsync(new Choosing()));

    private async Task<(ClaudeModel Model, ClaudeAccess Access)> AskAsync(StudyState state)
    {
        var claude = new FakeClaude();
        using var pages = claude.OpenPages();
        var question = new ClaudeQuestion<Reply>(state, Subject.CetaceanBiology, "", "{}", JsonContext.Default.Reply);
        await new StudyClaude(settings, claude).AskAsync(question, CancellationToken.None, pages);
        return claude.Asked;
    }

    private List<string> Build(ClaudeModel model, ClaudeAccess access) =>
        [.. ClaudeArguments.Build(model, "rules", "{}", access, settings)];

    private sealed class FakeClaude : IClaude
    {
        public (ClaudeModel Model, ClaudeAccess Access) Asked { get; private set; }

        public Task<T> AskAsync<T>(ClaudeRequest<T> request, CancellationToken cancellation)
        {
            Asked = (request.Model, request.Access);
            return Task.FromResult((T)(object)Reply.Plain(""));
        }

        public IReadPages OpenPages() => ReadPages.Create();
    }
}
