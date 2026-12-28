using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class TopicTests : IDisposable
{
    private const string First = "las ballenas francas tienen callosidades en la cabeza";
    private const string Second = "los zifios bucean a gran profundidad para comer calamares";
    private readonly string folder = Directory.CreateTempSubdirectory("topics-").FullName;
    private readonly AppSettings settings;
    private readonly StudyNotes notes;

    public TopicTests()
    {
        settings = new(folder, "obscura", "claude", 5318, new("https://example.com/"));
        var subject = Directory.CreateDirectory(settings.NotesOf(Subject.CetaceanBiology)).FullName;
        File.WriteAllText(Path.Combine(subject, "apuntes.txt"), $"Portada\nTema 1\n{First}\nTema 2\n{Second}\nTema 1\n");
        File.WriteAllText(Path.Combine(subject, "extra.txt"), "todo este archivo es del segundo tema");
        File.WriteAllText(
            Path.Combine(subject, "topics.json"),
            """
            [{"id":"1","title":"Uno","starts":[{"file":"apuntes.txt","line":"Tema 1"}]},
             {"id":"2","title":"Dos","starts":[{"file":"apuntes.txt","line":"Tema 2"},{"file":"extra.txt"}]}]
            """
        );
        notes = new(settings, new ActivityLog(settings, TimeProvider.System));
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public void Questions_outside_the_chosen_topics_are_rejected()
    {
        Assert.True(IsVerified(First, "1"));
        Assert.False(IsVerified(Second, "1"));
        Assert.True(IsVerified(Second, "1", "2"));
        Assert.True(IsVerified("todo este archivo es del segundo tema", "2"));
        Assert.True(notes.Contains(Subject.CetaceanBiology, Second));
    }

    [Fact]
    public void The_choice_is_kept_and_all_topics_means_no_limit()
    {
        var topics = new TopicStore(settings, notes);
        Assert.Null(topics.ChosenOf(Subject.CetaceanBiology));
        topics.Choose(new(Subject.CetaceanBiology, ["1", "invented"]));
        Assert.Equal(["1"], new TopicStore(settings, notes).ChosenOf(Subject.CetaceanBiology)!.Value);
        topics.Choose(new(Subject.CetaceanBiology, ["2", "1"]));
        Assert.Null(topics.ChosenOf(Subject.CetaceanBiology));
    }

    [Fact]
    public void Nothing_is_prepared_without_topics()
    {
        var asked = new ExamRequested(Samples.Mock);
        Assert.Null(TaskMachine.Start(new Choosing(), asked, _ => []));
        var started = Assert.IsType<Generating>(TaskMachine.Start(new Choosing(), asked, _ => ["1"]));
        Assert.Equal(["1"], started.Request.Topics!.Value);
    }

    private bool IsVerified(string quote, params string[] chosen) =>
        notes.Verifies(Subject.CetaceanBiology, new("Apuntes", "Tema", quote), null, [.. chosen]);
}
