using System.Reflection;
using ExamTrainer.Core.Logging;
using ExamTrainer.Updates.Domain;

namespace ExamTrainer.Updates.Application;

public sealed class Updater(IReleaseSource source, IProgramInstaller installer, ActivityLog log)
{
    private const string Latest = "latest/download/latest.json";
    private static readonly TimeSpan SearchLimit = TimeSpan.FromSeconds(10);
    private static readonly Version Current =
        Assembly.GetExecutingAssembly().GetName().Version ?? new();
    private Release? next;

    public ReleaseView View => new(Current.ToString(3), next?.Version, false);

    public async Task<bool> InstallAsync(CancellationToken cancellation)
    {
        if (next is not { } release)
            return false;
        try
        {
            var package = await source.DownloadAsync(
                $"download/v{release.Version}/{release.File}",
                cancellation
            );
            if (!release.Matches(package))
            {
                log.Error("update", $"{release.File} does not match its signature");
                return false;
            }
            installer.Replace(package);
            log.Note("update", $"Installed {release.Version}");
            installer.Restart();
            return true;
        }
        catch (Exception error) when (error is HttpRequestException or IOException or InvalidDataException)
        {
            log.Error("update", error.ToString());
            return false;
        }
    }

    public async Task<ReleaseView> SearchAsync(CancellationToken cancellation)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        limit.CancelAfter(SearchLimit);
        try
        {
            var manifest = await source.DownloadAsync(Latest, limit.Token);
            var signature = await source.DownloadAsync($"{Latest}.sig", limit.Token);
            var release = Release.Verify(manifest, signature, Release.PublicKey);
            if (release is null)
                log.Error("update", "The signature of latest.json is not valid");
            next = release?.IsNewerThan(new(Current.ToString(3))) == true ? release : null;
            return View with { IsChecked = release is not null };
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            cancellation.ThrowIfCancellationRequested();
            log.Error("update", error.Message);
            return View;
        }
    }
}
