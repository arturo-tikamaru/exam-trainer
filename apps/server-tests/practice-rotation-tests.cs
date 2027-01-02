using System.Collections.Immutable;
using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public class PracticeRotationTests
{
    private static readonly Sketch Photo = new(
        10,
        10,
        [new("sea", "Mar", [new(0, 0), new(0, 10)])],
        [new("zmt", "ZMT", "#fff", new(new(0, 5), new(5, 5)), new("sea", 1, 1), new("sea", 1, 1))]
    );
    private static readonly Diagram Scheme = new(
        10,
        10,
        1,
        1,
        [new("a", "Playa", [], 0, 0, new(0, 0)), new("b", "Duna", [], 0, 0, new(0, 0))]
    );
    private static readonly Practice Practice = new(
        new[] { "foto-1", "foto-2", "foto-3" }.ToImmutableDictionary(image => image, _ => Photo),
        new[] { "esquema-1", "esquema-2" }.ToImmutableDictionary(image => image, _ => Scheme)
    );

    [Fact]
    public void A_full_exam_has_a_diagram_and_a_photo_she_has_not_seen() =>
        Assert.Equal(["esquema-2", "foto-2"], Pick(2, false, Seen("foto-1", "esquema-1")).Order());

    [Fact]
    public void No_image_comes_twice_in_a_row_and_all_of_them_come_out()
    {
        var exams = new List<StudyRecord>();
        for (var exam = 0; exam < 12; exam++)
        {
            var picked = Pick(2, false, [.. exams]);
            if (exams.Count > 0)
                Assert.Empty(picked.Intersect(exams[0].Review.Exam.Questions.Select(question => question.Image!)));
            exams.Insert(0, Seen([.. picked]));
        }
        Assert.Equal(5, exams.SelectMany(exam => exam.Review.Exam.Questions).Select(question => question.Image).Distinct().Count());
    }

    [Fact]
    public void Short_exams_alternate_photos_and_diagrams()
    {
        Assert.Equal(["esquema-1"], Pick(1, false));
        Assert.Equal(["foto-1"], Pick(1, false, Seen("esquema-1")));
    }

    [Fact]
    public void Once_all_are_seen_the_weakest_comes_first() =>
        Assert.Equal(
            ["esquema-2"],
            Pick(1, false, Seen("foto-1"), Seen("foto-2"), Seen("foto-3"), Knows("esquema-1", 2), Knows("esquema-2", 1))
        );

    [Fact]
    public void Mistakes_go_back_to_what_she_failed() =>
        Assert.Equal(["esquema-2"], Pick(1, true, Knows("esquema-2", 1), Knows("esquema-1", 2)));

    [Fact]
    public void What_is_waiting_counts_as_seen() =>
        Assert.Equal(
            ["esquema-2", "foto-2"],
            new PracticeRotation(Practice, [], Seen("foto-1", "esquema-1").Review.Exam.Questions).Pick(2, false).Order()
        );

    [Fact]
    public void Old_practice_that_only_allowed_writing_is_outdated()
    {
        var old = new EssayQuestion("p1", "Sitúa", Samples.Notes, 1, ["a"]) { Image = "foto-1" };
        Assert.True(Practice.IsOutdated(old));
        Assert.False(Practice.IsOutdated(old with { Sketch = Photo }));
        Assert.False(Practice.IsOutdated(old with { Image = null }));
        Assert.False(Practice.None.IsOutdated(old));
    }

    private static ImmutableArray<string> Pick(int count, bool isForMistakes, params StudyRecord[] newestFirst) =>
        new PracticeRotation(Practice, newestFirst, []).Pick(count, isForMistakes);

    private static StudyRecord Seen(params string[] images) => Record(images, 0);

    private static StudyRecord Knows(string diagram, int right) => Record([diagram], right);

    private static StudyRecord Record(string[] images, int right)
    {
        var questions = images.Select(image => (Question)new EssayQuestion(image, "Coloca", Samples.Notes, 1, ["a"])
        {
            Image = image,
            Sketch = Practice.Sketches.GetValueOrDefault(image),
            Diagram = Practice.Diagrams.GetValueOrDefault(image),
        });
        var labels = Scheme.Boxes.Take(right).ToImmutableDictionary(box => box.Id, box => box.Name);
        var answers = images.ToImmutableDictionary(image => image, _ => new Answer(null, "", null, labels));
        var exam = Samples.Exam with { Questions = [.. questions] };
        return new("r", Samples.Now, new(exam, answers, ExamMode.Mock, []), []);
    }
}
