using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(ExamJob), "exam")]
[JsonDerivedType(typeof(CardsJob), "cards")]
public abstract record Job;

public sealed record ExamJob(ExamRequest Request) : Job;

public sealed record CardsJob(Subject Subject, ImmutableArray<string>? Topics = null) : Job;
