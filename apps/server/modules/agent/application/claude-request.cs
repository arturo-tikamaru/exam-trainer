using System.Text.Json.Serialization.Metadata;
using ExamTrainer.Core;

namespace ExamTrainer.Agent.Application;

public enum ClaudeModel
{
    Opus,
    Sonnet,
}

public sealed record ClaudeRequest<T>(
    string Task,
    ClaudeModel Model,
    string Rules,
    string Prompt,
    string Schema,
    JsonTypeInfo<T> Output,
    string Folder,
    ClaudeAccess Access,
    TimeSpan Timeout
);

public interface IClaude
{
    Task<T> AskAsync<T>(ClaudeRequest<T> request, CancellationToken cancellation);

    IReadPages OpenPages();
}

public interface IReadPages : IDisposable
{
    string Folder { get; }

    void Add(Uri address, string text);

    WebFinding? Confirm(WebFinding finding);
}
