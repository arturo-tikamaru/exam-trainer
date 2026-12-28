using ExamTrainer.Core.Logging;

namespace ExamTrainer.Core.Host;

public sealed record ScreenError(string Message);

public static class LogRoutes
{
    public static void MapLogs(this WebApplication app)
    {
        app.MapPost(
            "/api/errors",
            (ScreenError error, ActivityLog log) =>
            {
                log.Error("screen", error.Message);
                return Results.NoContent();
            }
        );
        app.MapPost(
            "/api/logs",
            (AppSettings settings, TimeProvider clock) =>
            {
                var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                var package = LogPackage.Create(settings.StudyFolder, desktop, clock.GetLocalNow());
                LogPackage.Reveal(Path.Combine(desktop, package.Name));
                return package;
            }
        );
    }
}
