using ExamTrainer.Domain;

namespace ExamTrainer.Storage;

public sealed class SessionFile(AppSettings settings)
{
    private readonly string path = Path.Combine(settings.StudyFolder, "session.json");

    public StudyState Load() =>
        JsonFiles.Read(path, JsonContext.Default.StudyState) switch
        {
            Taking taking => taking,
            Reporting { Paused: Taking } reporting => new WritingReport(
                reporting.Paused,
                reporting.PausedAt,
                reporting.Ticket
            ),
            _ => new Choosing(),
        };

    public void Save(StudyState state) => JsonFiles.Write(path, state, JsonContext.Default.StudyState);
}
