using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExamTrainer.Domain;

namespace ExamTrainer.Claude;

public sealed record ChoiceDraft(
    string Prompt,
    ImmutableArray<string> Options,
    int CorrectIndex,
    string Explanation,
    Source Source,
    string? Image = null
)
{
    private const int OptionCount = 4;

    [JsonIgnore]
    public bool IsValid =>
        Options.Length == OptionCount
        && CorrectIndex is >= 0 and < OptionCount
        && Options.Distinct().Count() == OptionCount;

    public Question ToQuestion(string id) =>
        new ChoiceQuestion(id, Prompt, Source, Options, CorrectIndex, Explanation) { Image = Image };
}

public sealed record ExamDraft(
    ImmutableArray<ChoiceDraft> Choices,
    ImmutableArray<EssayDraft> Essays
)
{
    public Exam? ToExam(ExamRequest request, Func<Source, string?, bool> isVerified)
    {
        var plan = ExamBlueprint.For(request);
        var choices = Choices
            .Where(draft => draft.IsValid && isVerified(draft.Source, draft.Image))
            .Take(plan.Choices)
            .ToList();
        var confirmed = Essays.Select(draft => draft.Confirm(isVerified)).OfType<EssayDraft>();
        var essays = (plan.HasPractical ? PracticalLast(confirmed, plan) : confirmed.Take(plan.Essays)).ToList();
        if (choices.Count < plan.Choices || essays.Count < plan.Essays)
            return null;
        var questions = choices
            .Select(draft => draft.ToQuestion(NewId()))
            .Concat(
                essays.Select(draft => draft.ToQuestion(NewId(), plan.EssayPoints))
            );
        return new(
            request.Subject,
            Subjects.TitleOf(request.Subject),
            plan.Minutes,
            plan.WrongAnswerPenalty,
            plan.ChoicePoints,
            [.. questions]
        );
    }

    private static IEnumerable<EssayDraft> PracticalLast(IEnumerable<EssayDraft> drafts, ExamBlueprint plan)
    {
        var byKind = drafts.ToLookup(draft => draft.Image is not null);
        var practical = byKind[true].Take(plan.Images).ToList();
        return byKind[false].Take(plan.Essays - practical.Count).Concat(practical);
    }

    private static string NewId() => Guid.NewGuid().ToString("N");
}

public sealed record GradesDraft(ImmutableArray<EssayGrade> Grades);

public sealed record CardDraft(string Front, string Back, Source Source, string? Image = null);

public sealed record CardsDraft(ImmutableArray<CardDraft> Cards);

public sealed record EssayToGrade(EssayQuestion Question, string Answer);

public sealed record ClaudeOutput(
    [property: JsonPropertyName("is_error")] bool IsError,
    string? Result = null,
    [property: JsonPropertyName("structured_output")] JsonElement? StructuredOutput = null
);
