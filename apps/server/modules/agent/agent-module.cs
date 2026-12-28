using ExamTrainer.Agent.Application;
using ExamTrainer.Agent.Infra;
using ExamTrainer.Agent.Presentation;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;

namespace ExamTrainer.Agent;

public static class AgentModule
{
    public static IServiceCollection AddAgent(this IServiceCollection services) =>
        services.AddSingleton<ClaudeProcess>().AddSingleton<IClaude, ClaudeProgram>();

    public static async Task RunWebToolsAsync(AppSettings settings)
    {
        var folder =
            Environment.GetEnvironmentVariable(ReadPages.FolderVariable)
            ?? throw new InvalidOperationException($"Set {ReadPages.FolderVariable}");
        var log = new ActivityLog(settings, TimeProvider.System);
        var claude = new ClaudeProgram(settings, new ClaudeProcess(log));
        await WebTools.RunAsync(new PageDesk(claude, new Obscura(settings), new ReadPages(folder), log));
    }
}
