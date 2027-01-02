using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

public sealed record Point(double X, double Y);

public sealed record Stroke(Point From, Point To);

public sealed record Limit(string Id, string Name, ImmutableArray<Point> Points);

public sealed record Edge(string Limit, double? TowardSea, double? TowardLand);

public sealed record Zone(string Id, string Name, string Color, Stroke Solution, Edge Sea, Edge Land);

public sealed record Sketch(
    int Width,
    int Height,
    ImmutableArray<Limit> Limits,
    ImmutableArray<Zone> Zones
)
{
    public LimitLine LineOf(string limitId) => new(Limits.First(limit => limit.Id == limitId));
}

[JsonConverter(typeof(JsonStringEnumConverter<ZoneVerdict>))]
public enum ZoneVerdict
{
    [JsonStringEnumMemberName("right")] Right,
    [JsonStringEnumMemberName("close")] Close,
    [JsonStringEnumMemberName("wrong")] Wrong,
    [JsonStringEnumMemberName("missing")] Missing,
}

public sealed record EndResult(Point Marked, Point Expected, string? Problem);

public sealed record ZoneResult(
    string ZoneId,
    ZoneVerdict Verdict,
    EndResult? Sea = null,
    EndResult? Land = null
)
{
    private const double CloseShare = 0.5;

    [JsonIgnore]
    public double Share =>
        Verdict switch
        {
            ZoneVerdict.Right => 1,
            ZoneVerdict.Close => CloseShare,
            _ => 0,
        };
}
