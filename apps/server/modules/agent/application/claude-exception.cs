using System.Text.RegularExpressions;
using ExamTrainer.Core;

namespace ExamTrainer.Agent.Application;

public sealed partial class ClaudeException(FailureReason code, string message, string hint)
    : Exception(message)
{
    public FailureReason Code { get; } = code;

    public string Hint { get; } = hint;

    public static ClaudeException Explain(string output)
    {
        if (SignedOut().IsMatch(output))
            return new(FailureReason.SignedOut, output, "Run claude and sign in again");
        if (LimitReached().IsMatch(output))
            return new(FailureReason.LimitReached, output, "Wait until the plan limit resets");
        return Offline().IsMatch(output)
            ? new(FailureReason.Offline, output, "Check the connection")
            : new(FailureReason.Unexpected, output, "Read the message from Claude Code");
    }

    [GeneratedRegex("log ?in|api key|oauth|authenticat|401", RegexOptions.IgnoreCase)]
    private static partial Regex SignedOut();

    [GeneratedRegex("limit|429|overloaded|529", RegexOptions.IgnoreCase)]
    private static partial Regex LimitReached();

    [GeneratedRegex("network|connect|ENOTFOUND|ECONN|fetch failed", RegexOptions.IgnoreCase)]
    private static partial Regex Offline();
}
