using System.Text.Json;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class OpinionTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("opinions-").FullName;
    private readonly AppSettings settings;

    public OpinionTests() => settings = new(folder, "obscura", "claude", 5318, new("https://example.com/"));

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Theory]
    [InlineData(Opinion.Easy, "", true)]
    [InlineData(Opinion.OutOfScope, "No lo hemos dado", true)]
    [InlineData(Opinion.BadlyPut, "", false)]
    [InlineData(Opinion.BadlyPut, "   ", false)]
    [InlineData(Opinion.BadlyPut, "Tiene dos respuestas", true)]
    [InlineData(null, "", false)]
    public void A_badly_put_question_needs_an_explanation(Opinion? opinion, string text, bool isKept) =>
        Assert.Equal(isKept, From(opinion, text) is not null);

    [Fact]
    public void Endless_notes_are_refused() => Assert.Null(From(Opinion.Easy, new string('a', 301)));

    [Fact]
    public void The_last_opinion_replaces_the_previous_one_and_survives_a_restart()
    {
        var store = new OpinionStore(settings);
        store.Save(From(Opinion.Easy, "")!);
        store.Save(From(Opinion.BadlyPut, "Es ambigua")!);
        var opinion = Assert.Single(new OpinionStore(settings).NewestFirst);
        Assert.Equal((Opinion.BadlyPut, "Es ambigua"), (opinion.Opinion, opinion.Text));
        store.Forget("c1");
        Assert.Empty(new OpinionStore(settings).NewestFirst);
    }

    [Fact]
    public void The_agent_reads_what_she_thought()
    {
        Assert.Equal("", OpinionPrompts.ForExam([]));
        var prompt = OpinionPrompts.ForExam([From(Opinion.OutOfScope, "No dado")!]);
        Assert.Contains("\"opinion\":\"No entra\"", prompt);
        Assert.Contains("\"note\":\"No dado\"", prompt);
    }

    [Fact]
    public void Events_from_the_screen_are_understood()
    {
        var json = """{"type":"question-judged","questionId":"c1","opinion":"out-of-scope","text":"x"}""";
        Assert.Equal(
            new QuestionJudged("c1", Opinion.OutOfScope, "x"),
            JsonSerializer.Deserialize(json, JsonContext.Default.StudyEvent)
        );
    }

    private static QuestionOpinion? From(Opinion? opinion, string text) =>
        QuestionOpinion.From(new("c1", opinion, text), Samples.Exam, Samples.Now);
}
