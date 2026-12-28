using System.Text.Json.Nodes;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public class AnonymousTests
{
    private static readonly Anonymous Cleaner = new("marta");

    [Fact]
    public void Conversations_keep_what_was_said_and_lose_who_said_it()
    {
        var clean = Cleaner.CleanConversation(
            """
            {"type":"request","task":"Practicing","prompt":"Su duda: ¿qué es f?"}
            {"type":"system","subtype":"init","cwd":"C:\\Users\\marta\\Estudiar","session_id":"SECRET","claude_code_version":"2.1.358","model":"claude-opus-5-6"}
            {"type":"rate_limit_event","rate_limit_info":{"status":"SECRET"}}
            {"type":"assistant","request_id":"SECRET","message":{"id":"SECRET","role":"assistant","content":[{"type":"thinking","thinking":"","signature":"SECRET"},{"type":"tool_use","name":"Read","input":{"file_path":"C:\\Users\\Marta\\Estudiar\\apuntes.txt"}}]}}
            {"type":"result","uuid":"SECRET","credential_expires_at":"SECRET","result":"{\"a\":\"C:\\\\Users\\\\marta\\\\x\"}","num_turns":2}
            """
        );
        Assert.DoesNotContain("SECRET", clean);
        Assert.DoesNotContain("marta", clean, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("¿qué es f?", clean);
        Assert.Contains("2.1.358", clean);
        Assert.Contains("claude-opus-5-6", clean);
        var lines = clean.TrimEnd().Split('\n').Select(line => JsonNode.Parse(line)!).ToList();
        Assert.Equal(4, lines.Count);
        Assert.Equal("~\\Estudiar\\apuntes.txt", (string?)lines[2]["message"]!["content"]![1]!["input"]!["file_path"]);
    }

    [Theory]
    [InlineData("Could not find '/Users/marta/Estudiar/a.txt'", "Could not find '~/Estudiar/a.txt'")]
    [InlineData("Los exámenes que ha pasado Marta", "Los exámenes que ha pasado estudiante")]
    [InlineData("martillo y martas", "martillo y martas")]
    public void Only_the_user_is_hidden(string text, string expected) =>
        Assert.Equal(expected, Cleaner.CleanText(text));
}
