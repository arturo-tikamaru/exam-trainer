using System.Collections.Immutable;
using System.Text.Json;
using ExamTrainer.Study.Domain;
using Xunit;

namespace ExamTrainer.Tests;

public class DiagramTests
{
    private static readonly Diagram Coast = new(
        900,
        600,
        170,
        34,
        [
            Named("aguas", "Aguas litorales"),
            Named("tierras", "Tierras litorales"),
            Named("borde", "Borde litoral"),
            Named("frente", "Frente litoral"),
            Named("zmt", "ZMT", "zona marítimo-terrestre"),
        ]
    );

    [Theory]
    [InlineData("aguas", "  AGUAS LITORALES ", true)]
    [InlineData("aguas", "Las aguas litorales", true)]
    [InlineData("aguas", "aguas litoarles", true)]
    [InlineData("aguas", "Tierras litorales", false)]
    [InlineData("aguas", "aguas", false)]
    [InlineData("borde", "frente litoral", false)]
    [InlineData("zmt", "zmt", true)]
    [InlineData("zmt", "Zona maritimo terrestre", true)]
    [InlineData("zmt", "ZMA", false)]
    [InlineData("zmt", "", false)]
    public void Names_are_right_despite_accents_and_typos(string box, string written, bool isRight)
    {
        var results = DiagramGrader.Grade(Coast, ImmutableDictionary<string, string>.Empty.Add(box, written));
        Assert.Equal(isRight, results.Single(result => result.BoxId == box).IsRight);
    }

    [Fact]
    public void Every_exact_name_is_right_and_empty_boxes_are_not()
    {
        var labels = Coast.Boxes.ToImmutableDictionary(box => box.Id, box => box.Name);
        Assert.All(DiagramGrader.Grade(Coast, labels), result => Assert.True(result.IsRight));
        Assert.All(DiagramGrader.Grade(Coast, null), result => Assert.False(result.IsRight));
    }

    [Fact]
    public void Labels_survive_being_saved()
    {
        var answer = new Answer(null, "texto", null, ImmutableDictionary<string, string>.Empty.Add("zmt", "ZMT"));
        var json = JsonSerializer.Serialize(answer, JsonContext.Default.Answer);
        Assert.Equal("""{"essay":"texto","labels":{"zmt":"ZMT"}}""", json);
        Assert.Equal("ZMT", JsonSerializer.Deserialize(json, JsonContext.Default.Answer)!.Labels!["zmt"]);
    }

    private static Box Named(string id, string name, params string[] accepts) =>
        new(id, name, [.. accepts], 0, 0, new(0, 0));
}
