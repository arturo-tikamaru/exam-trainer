using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public static class SketchGrader
{
    private const double CloseMargin = 14;

    public static ImmutableArray<ZoneResult> Grade(
        Sketch sketch,
        ImmutableDictionary<string, Stroke>? marks
    ) =>
        [
            .. sketch.Zones.Select(zone =>
                marks?.GetValueOrDefault(zone.Id) is { } stroke
                    ? Grade(sketch, zone, stroke)
                    : new(zone.Id, ZoneVerdict.Missing)
            ),
        ];

    private static ZoneResult Grade(Sketch sketch, Zone zone, Stroke stroke)
    {
        var (seaLine, landLine) = (sketch.LineOf(zone.Sea.Limit), sketch.LineOf(zone.Land.Limit));
        var isFromSea =
            landLine.SeawardDistanceOf(stroke.From) >= landLine.SeawardDistanceOf(stroke.To);
        var (sea, land) = isFromSea ? (stroke.From, stroke.To) : (stroke.To, stroke.From);
        var seaExcess = ExcessOf(zone.Sea, seaLine.SeawardDistanceOf(sea));
        var landExcess = ExcessOf(zone.Land, landLine.SeawardDistanceOf(land));
        var expectedSea = seaExcess == 0 ? sea : seaLine.CrossingOf(stroke, sea);
        var expectedLand = landExcess == 0 ? land : landLine.CrossingOf(stroke, land);
        if (expectedSea is null || expectedLand is null)
            (expectedSea, expectedLand) = (zone.Solution.From, zone.Solution.To);
        return new(
            zone.Id,
            VerdictOf(Math.Max(Math.Abs(seaExcess), Math.Abs(landExcess))),
            new(sea, expectedSea, ProblemOf("del agua", seaExcess, seaLine)),
            new(land, expectedLand, ProblemOf("de tierra", -landExcess, landLine))
        );
    }

    private static double ExcessOf(Edge edge, double seaward) =>
        seaward > edge.TowardSea ? seaward - edge.TowardSea.Value
        : -seaward > edge.TowardLand ? seaward + edge.TowardLand.Value
        : 0;

    private static ZoneVerdict VerdictOf(double excess) =>
        excess switch
        {
            0 => ZoneVerdict.Right,
            <= CloseMargin => ZoneVerdict.Close,
            _ => ZoneVerdict.Wrong,
        };

    private static string? ProblemOf(string side, double outward, LimitLine line) =>
        outward == 0
            ? null
            : $"Por el lado {side}, tu marca {(outward > 0 ? "se pasa" : "se queda corta")}: el límite es {line.Name}.";
}
