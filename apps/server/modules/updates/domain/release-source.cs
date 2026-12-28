namespace ExamTrainer.Updates.Domain;

public interface IReleaseSource
{
    Task<byte[]> DownloadAsync(string file, CancellationToken cancellation);
}

public interface IProgramInstaller
{
    void Replace(byte[] package);

    void Restart();
}
