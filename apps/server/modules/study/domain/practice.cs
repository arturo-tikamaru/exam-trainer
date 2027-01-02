using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed record Practice(
    ImmutableDictionary<string, Sketch> Sketches,
    ImmutableDictionary<string, Diagram> Diagrams
)
{
    public static readonly Practice None = new(
        ImmutableDictionary<string, Sketch>.Empty,
        ImmutableDictionary<string, Diagram>.Empty
    );

    public bool IsEmpty => Sketches.IsEmpty && Diagrams.IsEmpty;

    public bool IsOutdated(Question question) =>
        !IsEmpty && question is EssayQuestion { Image: not null, Sketch: null, Diagram: null };

    public Practice Without(ImmutableArray<string> images) =>
        new(Sketches.RemoveRange(images), Diagrams.RemoveRange(images));

    public Practice Only(ImmutableArray<string> images) =>
        new(
            Sketches.RemoveRange(Sketches.Keys.Except(images)),
            Diagrams.RemoveRange(Diagrams.Keys.Except(images))
        );
}
