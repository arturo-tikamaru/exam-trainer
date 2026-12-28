using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using ExamTrainer.Logging;

namespace ExamTrainer.Updates;

public sealed class Updater(AppSettings settings, HttpClient http, ActivityLog log)
{
    public const string RestartCommand = "after-update";
    private static readonly TimeSpan SearchLimit = TimeSpan.FromSeconds(10);
    private static readonly Version Current =
        Assembly.GetExecutingAssembly().GetName().Version ?? new();
    private Release? next;

    public ReleaseView View => new(Current.ToString(3), next?.Version, false);

    public async Task<bool> InstallAsync(CancellationToken cancellation)
    {
        var program = Environment.ProcessPath;
        if (next is not { } release || program is null)
            return false;
        try
        {
            var package = await DownloadAsync(release.File, cancellation);
            if (!release.Matches(package))
            {
                log.Error("update", $"{release.File} does not match its signature");
                return false;
            }
            Replace(program, package);
            log.Note("update", $"Installed {release.Version}");
            Process.Start(new ProcessStartInfo(program, RestartCommand) { UseShellExecute = false });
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
            var manifest = await DownloadAsync("latest.json", limit.Token);
            var signature = await DownloadAsync("latest.json.sig", limit.Token);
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

    private static void Replace(string program, byte[] package)
    {
        var draft = $"{program}.new";
        using (var unpacked = new GZipStream(new MemoryStream(package), CompressionMode.Decompress))
        using (var file = File.Create(draft))
            unpacked.CopyTo(file);
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(draft, File.GetUnixFileMode(program));
        File.Move(program, $"{program}.old", overwrite: true);
        File.Move(draft, program);
    }

    private async Task<byte[]> DownloadAsync(string file, CancellationToken cancellation)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(settings.UpdatesAddress, file));
        request.Headers.Add("x-updates-key", settings.UpdatesKey);
        using var response = await http.SendAsync(request, cancellation);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(cancellation);
    }
}
