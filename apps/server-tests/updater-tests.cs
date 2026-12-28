using System.Net;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;
using ExamTrainer.Updates.Application;
using ExamTrainer.Updates.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class UpdaterTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("updater-").FullName;

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public async Task An_unsigned_answer_never_becomes_an_update()
    {
        using var site = new FakeSite();
        using var http = new HttpClient(site);
        var settings = new AppSettings(folder, "obscura", "claude", 5318, new("https://example.com/releases/"));
        var updater = new Updater(
            new PublishedReleases(settings, http),
            new ProgramInstaller(),
            new ActivityLog(settings, TimeProvider.System)
        );
        var view = await updater.SearchAsync(TestContext.Current.CancellationToken);
        Assert.Equal((null, false), (view.Next, view.IsChecked));
        Assert.Equal(
            ["https://example.com/releases/latest/download/latest.json", "https://example.com/releases/latest/download/latest.json.sig"],
            site.Asked
        );
    }

    private sealed class FakeSite : HttpMessageHandler
    {
        public List<string> Asked { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellation)
        {
            Asked.Add(request.RequestUri!.ToString());
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"version":"9.9.9","file":"a.gz","sha256":"00"}"""),
                }
            );
        }
    }
}
