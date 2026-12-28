using ExamTrainer.Study.Application;
using ExamTrainer.Updates.Application;

namespace ExamTrainer.Updates.Presentation;

public static class UpdateRoutes
{
    public static void MapUpdates(this WebApplication app)
    {
        app.MapGet("/api/release", (Updater updater) => updater.View);
        app.MapPost(
            "/api/release/search",
            (Updater updater, CancellationToken cancellation) => updater.SearchAsync(cancellation)
        );
        app.MapPost(
            "/api/release",
            async (Updater updater, StudySession session, IHostApplicationLifetime lifetime) =>
            {
                if (!session.IsIdle || !await updater.InstallAsync(lifetime.ApplicationStopping))
                    return Results.Conflict();
                lifetime.StopApplication();
                return Results.NoContent();
            }
        );
    }
}
