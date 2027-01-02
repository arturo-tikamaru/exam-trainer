using System.Collections.Immutable;
using System.Text.Json;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using Xunit;

namespace ExamTrainer.Tests;

public class SketchTests
{
    private const int Precision = 6;

    private static readonly Sketch Beach = new(
        300,
        100,
        [Line("sea", 200), Line("shore", 150), Line("inner", 80)],
        [
            new("zmt", "ZMT", "#22b8ff", Mark(200, 150), new("sea", 30, 30), new("shore", 10, 10)),
            new("playa", "Playa", "#ffd60a", Mark(150, 80), new("shore", 10, 10), new("inner", 10, 10)),
            new("dpmt", "DPMT", "#4be36a", Mark(290, 80), new("sea", null, -40), new("inner", 10, 10)),
        ]
    );

    private static readonly EssayQuestion Question = new("e1", "Señala", Samples.Notes, 2, ["a"])
    {
        Image = "beach.jpg",
        Sketch = Beach,
    };

    [Fact]
    public void The_solution_from_class_is_right_in_either_direction()
    {
        var marks = Beach.Zones.ToImmutableDictionary(zone => zone.Id, zone => zone.Solution);
        var reversed = marks.ToImmutableDictionary(pair => pair.Key, pair => new Stroke(pair.Value.To, pair.Value.From));
        Assert.All(SketchGrader.Grade(Beach, marks), result => Assert.Equal(ZoneVerdict.Right, result.Verdict));
        Assert.All(SketchGrader.Grade(Beach, reversed), result => Assert.Equal(ZoneVerdict.Right, result.Verdict));
    }

    [Theory]
    [InlineData(160, 70, ZoneVerdict.Right)]
    [InlineData(161, 80, ZoneVerdict.Close)]
    [InlineData(150, 56, ZoneVerdict.Close)]
    [InlineData(150, 55, ZoneVerdict.Wrong)]
    [InlineData(120, 80, ZoneVerdict.Wrong)]
    public void The_margin_counts_in_the_verdict(double sea, double land, ZoneVerdict expected) =>
        Assert.Equal(expected, Grade("playa", Mark(sea, land)).Verdict);

    [Fact]
    public void A_wrong_end_says_which_way_and_where_it_goes()
    {
        var result = Grade("playa", Mark(200, 80));
        Assert.Equal("Por el lado del agua, tu marca se pasa: el límite es shore.", result.Sea!.Problem);
        Assert.Equal(new Point(150, 50), result.Sea.Expected);
        Assert.Null(result.Land!.Problem);
        Assert.Equal(new Point(80, 50), result.Land.Expected);
    }

    [Fact]
    public void Public_domain_must_reach_further_than_the_shore() =>
        Assert.Contains("se queda corta", Grade("dpmt", Mark(200, 80)).Sea!.Problem);

    [Fact]
    public void A_mark_along_the_coast_falls_back_to_the_solution()
    {
        var result = Grade("playa", new(new(20, 10), new(20, 90)));
        Assert.Equal(new Point(150, 50), result.Sea!.Expected);
        Assert.Equal(new Point(80, 50), result.Land!.Expected);
    }

    [Fact]
    public void Zones_and_key_points_share_the_points()
    {
        var answer = new Answer(null, "Texto", Marks("zmt", Mark(200, 150)));
        Assert.Equal(1, Points(answer, [new("e1", [0], "Bien")]), Precision);
        Assert.Equal(0.5, Points(answer, []), Precision);
    }

    [Fact]
    public void Marks_without_text_need_no_agent()
    {
        var answer = new AnswerGiven("e1", new(null, "", Marks("zmt", Mark(200, 150))));
        var exam = Samples.Exam with { Questions = [Question] };
        var state = Samples.Run(new TaskOpened(new Ready(Samples.Mock, exam)), new ExamStarted(), answer, new ExamSubmitted());
        Assert.Equal(0.5, Assert.IsType<Reviewing>(state).Result.Total, Precision);
    }

    [Fact]
    public void A_marked_answer_survives_being_sent()
    {
        const string Json = """{"essay":"Texto","marks":{"zmt":{"from":{"x":1,"y":2},"to":{"x":3.5,"y":4}}}}""";
        var answer = JsonSerializer.Deserialize(Json, JsonContext.Default.Answer)!;
        Assert.Equal(new Stroke(new(1, 2), new(3.5, 4)), answer.Marks!["zmt"]);
        Assert.Equal(Json, JsonSerializer.Serialize(answer, JsonContext.Default.Answer));
    }

    [Fact]
    public void Only_photos_solved_in_class_can_be_marked()
    {
        var exam = Samples.Exam with { Questions = [Question, Question with { Id = "e2", Image = "cliff.jpg" }] };
        var marked = exam.WithPractice(
            new(ImmutableDictionary<string, Sketch>.Empty.Add("beach.jpg", Beach), ImmutableDictionary<string, Diagram>.Empty)
        );
        Assert.Equal([Beach, null], marked.Questions.Cast<EssayQuestion>().Select(question => question.Sketch));
    }

    [Fact]
    public void The_agent_never_sees_the_coordinates()
    {
        var described = PracticePrompts.Describe(Question);
        Assert.Contains("ZMT, Playa, DPMT", described);
        Assert.DoesNotContain("\"points\":[", described);
    }

    private static ZoneResult Grade(string zone, Stroke stroke) =>
        SketchGrader.Grade(Beach, Marks(zone, stroke)).Single(result => result.ZoneId == zone);

    private static double Points(Answer answer, ImmutableArray<EssayGrade> grades) =>
        ExamResult
            .Of(Samples.Exam with { Questions = [Question] }, Samples.NoAnswers.Add("e1", answer), grades)
            .Total;

    private static ImmutableDictionary<string, Stroke> Marks(string zone, Stroke stroke) =>
        ImmutableDictionary<string, Stroke>.Empty.Add(zone, stroke);

    private static Stroke Mark(double sea, double land) => new(new(sea, 50), new(land, 50));

    private static Limit Line(string name, double x) => new(name, name, [new(x, 100), new(x, 0)]);
}
