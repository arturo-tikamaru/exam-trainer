namespace ExamTrainer.Study.Domain;

public sealed class LimitLine(Limit limit)
{
    private const int TieDigits = 6;

    private readonly List<(Point Start, Point End)> segments =
    [
        .. limit.Points.Zip(limit.Points.Skip(1)),
    ];

    public string Name => limit.Name;

    public double SeawardDistanceOf(Point point)
    {
        var (distance, side) = segments
            .Select(segment => Measure(segment.Start, segment.End, point))
            .OrderBy(measure => Math.Round(measure.Distance, TieDigits))
            .ThenByDescending(measure => Math.Abs(measure.Side))
            .First();
        return side < 0 ? -distance : distance;
    }

    public Point? CrossingOf(Stroke stroke, Point near) =>
        segments
            .Select(segment => Cross(segment.Start, segment.End, stroke))
            .OfType<Point>()
            .OrderBy(crossing => Distance(crossing, near))
            .FirstOrDefault();

    private static (double Distance, double Side) Measure(Point start, Point end, Point point)
    {
        var (dx, dy) = (end.X - start.X, end.Y - start.Y);
        var (px, py) = (point.X - start.X, point.Y - start.Y);
        var along = Math.Clamp((dx * px + dy * py) / (dx * dx + dy * dy), 0, 1);
        var nearest = new Point(start.X + along * dx, start.Y + along * dy);
        return (Distance(nearest, point), (dx * py - dy * px) / Math.Sqrt(dx * dx + dy * dy));
    }

    private static Point? Cross(Point start, Point end, Stroke stroke)
    {
        var (dx, dy) = (end.X - start.X, end.Y - start.Y);
        var (sx, sy) = (stroke.To.X - stroke.From.X, stroke.To.Y - stroke.From.Y);
        var (ox, oy) = (stroke.From.X - start.X, stroke.From.Y - start.Y);
        var determinant = dx * sy - dy * sx;
        var along = determinant == 0 ? -1 : (ox * sy - oy * sx) / determinant;
        return along is >= 0 and <= 1 ? new(start.X + along * dx, start.Y + along * dy) : null;
    }

    private static double Distance(Point one, Point other) =>
        Math.Sqrt(Math.Pow(one.X - other.X, 2) + Math.Pow(one.Y - other.Y, 2));
}
