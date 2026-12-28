using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public sealed class StudyNotesTests : IDisposable
{
    private const string Quote = "el eco entra por la grasa de la mandíbula inferior";
    private readonly string folder = Directory.CreateTempSubdirectory("study-").FullName;
    private readonly ActivityLog log;
    private readonly StudyNotes notes;

    public StudyNotesTests()
    {
        var settings = new AppSettings(folder, "obscura", "claude", 5318, new("https://example.com/"));
        var subjectFolder = settings.NotesOf(Subject.CetaceanBiology);
        Directory.CreateDirectory(subjectFolder);
        File.WriteAllText(
            Path.Combine(subjectFolder, "apuntes.txt"),
            "En los odontocetos, EL ECO entra\npor la grasa de la  mandi\u0301bula inferior."
        );
        File.WriteAllText(Path.Combine(subjectFolder, "plan.md"), "Un resumen que no es de la universidad");
        Directory.CreateDirectory(Path.Combine(subjectFolder, "images"));
        File.WriteAllText(Path.Combine(subjectFolder, "images", "head.jpg"), "");
        log = new(settings, TimeProvider.System);
        notes = new(settings, log);
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Theory]
    [InlineData(Quote, true)]
    [InlineData("el eco entra por el canal auditivo externo", false)]
    [InlineData("Un resumen que no es de la universidad", false)]
    [InlineData("el eco", false)]
    [InlineData("", false)]
    public void Only_real_quotes_count(string quote, bool expected) =>
        Assert.Equal(expected, notes.Contains(Subject.CetaceanBiology, quote));

    [Theory]
    [InlineData(null, true)]
    [InlineData("head.jpg", true)]
    [InlineData("invented.jpg", false)]
    [InlineData("../apuntes.txt", false)]
    [InlineData("catalog.md", false)]
    public void Only_images_from_the_notes_count(string? image, bool expected) =>
        Assert.Equal(expected, IsVerified(new("Apuntes", "Tema 7", Quote), image));

    [Fact]
    public void Invented_questions_never_reach_the_exam()
    {
        var invented = Draft("Inventada", "una frase que nadie ha escrito en los apuntes");
        var real = Enumerable.Range(1, 10).Select(number => Draft($"Real {number}", Quote));
        var essay = Essay(Quote, Quote, Quote, "un punto clave que nadie ha escrito en los apuntes");
        var exam = new ExamDraft([invented, .. real], [essay]).ToExam(Samples.Mock, IsVerified);
        Assert.Equal(11, exam?.Questions.Length);
        Assert.Equal(3, exam?.Questions.OfType<EssayQuestion>().Single().KeyPoints.Length);
        Assert.DoesNotContain(exam!.Questions, question => question.Prompt == "Inventada");
        Assert.Null(new ExamDraft([invented], [essay]).ToExam(Samples.Mock, IsVerified));
    }

    [Fact]
    public void Discarded_quotes_are_logged()
    {
        IsVerified(new("Apuntes", "Tema 7", "una frase que nadie ha escrito"), null);
        var line = File.ReadAllText(Assert.Single(Directory.GetFiles(log.Folder)));
        Assert.Contains("una frase que nadie ha escrito", line);
    }

    [Fact]
    public void An_essay_needs_enough_proven_key_points() =>
        Assert.Null(Essay(Quote, Quote, "otra frase que no aparece en ningún apunte").Confirm(IsVerified));

    private static EssayDraft Essay(params string[] quotes) =>
        new("Explica", [.. quotes.Select(quote => new KeyPointDraft("a", quote))], new("Apuntes", "Tema 7", Quote));

    private bool IsVerified(Source source, string? image) =>
        notes.Verifies(Subject.CetaceanBiology, source, image);

    private static ChoiceDraft Draft(string prompt, string quote) =>
        new(prompt, ["A", "B", "C", "D"], 0, "Porque sí", new("Apuntes", "Tema 7", quote));
}
