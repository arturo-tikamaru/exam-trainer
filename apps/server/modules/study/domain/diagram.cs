using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed record Box(
    string Id,
    string Name,
    ImmutableArray<string> Accepts,
    double X,
    double Y,
    Point Target
);

public sealed record Diagram(
    int Width,
    int Height,
    double BoxWidth,
    double BoxHeight,
    ImmutableArray<Box> Boxes
);

public sealed record BoxResult(string BoxId, bool IsRight);

public sealed record Practice(
    ImmutableDictionary<string, Sketch> Sketches,
    ImmutableDictionary<string, Diagram> Diagrams
);
