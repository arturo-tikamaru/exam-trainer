using System.Text.Json.Serialization;

namespace ExamTrainer.Study.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<Opinion>))]
public enum Opinion
{
    [JsonStringEnumMemberName("easy")] Easy,
    [JsonStringEnumMemberName("hard")] Hard,
    [JsonStringEnumMemberName("out-of-scope")] OutOfScope,
    [JsonStringEnumMemberName("badly-put")] BadlyPut,
}

public sealed record QuestionOpinion(
    string QuestionId,
    Subject Subject,
    string Prompt,
    string? Image,
    Opinion Opinion,
    string Text,
    DateTimeOffset At
)
{
    private const int MaxCharacters = 300;

    public static QuestionOpinion? From(QuestionJudged judged, Exam exam, DateTimeOffset now)
    {
        var text = judged.Text.Trim();
        if (judged.Opinion is not { } opinion || text.Length > MaxCharacters || (opinion == Opinion.BadlyPut && text == ""))
            return null;
        var question = exam.Questions.First(question => question.Id == judged.QuestionId);
        return new(question.Id, exam.Subject, question.Prompt, question.Image, opinion, text, now);
    }
}
