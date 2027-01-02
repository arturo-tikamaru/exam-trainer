using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<Subject>))]
public enum Subject
{
    [JsonStringEnumMemberName("coastal-planning")] CoastalPlanning,
    [JsonStringEnumMemberName("physical-oceanography")] PhysicalOceanography,
    [JsonStringEnumMemberName("cetacean-biology")] CetaceanBiology,
}

[JsonConverter(typeof(JsonStringEnumConverter<ExamFormat>))]
public enum ExamFormat
{
    [JsonStringEnumMemberName("full")] Full,
    [JsonStringEnumMemberName("short")] Brief,
    [JsonStringEnumMemberName("mistakes")] Mistakes,
}

[JsonConverter(typeof(JsonStringEnumConverter<ExamMode>))]
public enum ExamMode
{
    [JsonStringEnumMemberName("mock")] Mock,
    [JsonStringEnumMemberName("practice")] Practice,
}

public sealed record ExamRequest(
    Subject Subject,
    ExamFormat Format,
    ExamMode Mode,
    ImmutableArray<string>? Topics = null
);

public sealed record Source(string Document, string Section, string Quote);

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(ChoiceQuestion), "choice")]
[JsonDerivedType(typeof(EssayQuestion), "essay")]
public abstract record Question(string Id, string Prompt, Source Source)
{
    public string? Image { get; init; }
}

public sealed record ChoiceQuestion(
    string Id,
    string Prompt,
    Source Source,
    ImmutableArray<string> Options,
    int CorrectIndex,
    string Explanation
) : Question(Id, Prompt, Source);

public sealed record EssayQuestion(
    string Id,
    string Prompt,
    Source Source,
    double Points,
    ImmutableArray<string> KeyPoints
) : Question(Id, Prompt, Source)
{
    public Sketch? Sketch { get; init; }
    public Diagram? Diagram { get; init; }
}

public sealed record Exam(
    Subject Subject,
    string Title,
    int Minutes,
    double WrongAnswerPenalty,
    double ChoicePoints,
    ImmutableArray<Question> Questions
)
{
    public Exam WithPractice(Practice practice) =>
        this with
        {
            Questions =
            [
                .. Questions.Select(question =>
                    question is EssayQuestion { Image: { } image } essay
                        ? essay with
                        {
                            Sketch = practice.Sketches.GetValueOrDefault(image),
                            Diagram = practice.Diagrams.GetValueOrDefault(image),
                        }
                        : question
                ),
            ],
        };
}

public sealed record EssayGrade(
    string QuestionId,
    ImmutableArray<int> CoveredKeyPoints,
    string Comment
);

public sealed record Card(
    string Id,
    string Front,
    string Back,
    Source Source,
    int Streak,
    DateTimeOffset DueAt
)
{
    public string? Image { get; init; }
}
