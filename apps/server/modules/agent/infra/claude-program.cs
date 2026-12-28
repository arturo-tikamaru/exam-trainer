using ExamTrainer.Agent.Application;
using ExamTrainer.Core;

namespace ExamTrainer.Agent.Infra;

public sealed class ClaudeProgram(AppSettings settings, ClaudeProcess process) : IClaude
{
    public Task<T> AskAsync<T>(ClaudeRequest<T> request, CancellationToken cancellation) =>
        process.AskAsync(
            new ClaudeCall<T>(
                request.Task,
                settings.ClaudePath,
                ClaudeArguments.Build(request.Model, request.Rules, request.Schema, request.Access, settings),
                request.Folder,
                request.Prompt,
                request.Output,
                request.Timeout
            ),
            cancellation
        );

    public IReadPages OpenPages() => ReadPages.Create();
}
