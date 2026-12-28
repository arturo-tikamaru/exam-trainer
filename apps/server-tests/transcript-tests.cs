using ExamTrainer.Core.Logging;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class TranscriptTests
{
    [Fact]
    public void Transcripts_name_the_steps_and_leave_out_images()
    {
        var image = new string('A', 50_000);
        var transcript = new Transcript("Reviewing", ["--model", "opus"], "duda",
            """
            {"type":"assistant","message":{"content":[{"type":"tool_use","name":"Read","input":{"file":"a.jpg"}}]}}
            {"type":"user","message":{"content":[{"data":"IMAGE"}]}}
            {"type":"result","num_turns":2,"total_cost_usd":0.5,"modelUsage":{"claude-opus-5-6":{"inputTokens":3,"cacheReadInputTokens":4,"outputTokens":5}}}
            """.Replace("IMAGE", image)
        );
        Assert.DoesNotContain(image, transcript.Text);
        Assert.Equal(["Read {\"file\":\"a.jpg\"}"], transcript.Summary!.Steps);
        Assert.Equal(["claude-opus-5-6"], transcript.Summary.Models);
        Assert.Equal((7, 5, 2), (transcript.Summary.InputTokens, transcript.Summary.OutputTokens, transcript.Summary.Turns));
    }
}
