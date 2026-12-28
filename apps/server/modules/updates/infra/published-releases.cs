using ExamTrainer.Core;
using ExamTrainer.Updates.Domain;

namespace ExamTrainer.Updates.Infra;

public sealed class PublishedReleases(AppSettings settings, HttpClient http) : IReleaseSource
{
    public Task<byte[]> DownloadAsync(string file, CancellationToken cancellation) =>
        http.GetByteArrayAsync(new Uri(settings.UpdatesAddress, file), cancellation);
}
