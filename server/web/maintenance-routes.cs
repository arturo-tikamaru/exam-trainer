using ExamTrainer.Domain;
using ExamTrainer.Logging;
using ExamTrainer.Updates;

namespace ExamTrainer.Web;

public sealed record ScreenError(string Message);

public static class MaintenanceRoutes
{
    public static void MapMaintenance(this WebApplication app)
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
        app.MapGet("/api/release", (Updater updater) => updater.View);
        app.MapPost(
            "/api/release/search",
            (Updater updater, CancellationToken cancellation) => updater.SearchAsync(cancellation)
        );
        app.MapPost(
            "/api/release",
            async (Updater updater, StudySession session, IHostApplicationLifetime lifetime) =>
            {
                var isIdle = session.View.State is Choosing or ChoosingCards or BrowsingTickets;
                if (!isIdle || !await updater.InstallAsync(lifetime.ApplicationStopping))
                    return Results.Conflict();
                lifetime.StopApplication();
                return Results.NoContent();
            }
        );
    }
}
