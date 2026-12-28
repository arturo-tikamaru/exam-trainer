using ExamTrainer.Updates.Application;
using ExamTrainer.Updates.Domain;
using ExamTrainer.Updates.Infra;

namespace ExamTrainer.Updates;

public static class UpdatesModule
{
    public static IServiceCollection AddUpdates(this IServiceCollection services) =>
        services
            .AddSingleton<HttpClient>()
            .AddSingleton<IReleaseSource, PublishedReleases>()
            .AddSingleton<IProgramInstaller, ProgramInstaller>()
            .AddSingleton<Updater>();
}
