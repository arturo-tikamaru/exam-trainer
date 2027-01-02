using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public static class ExamTaking
{
    private static readonly ImmutableDictionary<string, Answer> NoAnswers = ImmutableDictionary<
        string,
        Answer
    >.Empty;

    public static StudyState Start(Ready ready, DateTimeOffset now) =>
        ready.Request.Mode == ExamMode.Practice
            ? new Practicing(ready.Exam, NoAnswers, 0)
            : new Answering(ready.Exam, NoAnswers, 0, now.AddMinutes(ready.Exam.Minutes));

    public static StudyState Apply(Taking state, StudyEvent happened) =>
        happened switch
        {
            AnswerGiven e when state.Exam.Questions.Any(question => question.Id == e.QuestionId) =>
                state with
                {
                    Answers = state.Answers.SetItem(e.QuestionId, e.Answer),
                },
            AnswerCleared e => state with
            {
                Answers = state.Answers.Remove(e.QuestionId),
                Unsure = state.Unsure?.Remove(e.QuestionId),
            },
            AnswerRated e when state.Answers.ContainsKey(e.QuestionId) => state with
            {
                Unsure = e.IsUnsure
                    ? (state.Unsure ?? []).Add(e.QuestionId)
                    : state.Unsure?.Remove(e.QuestionId),
            },
            QuestionOpened e when e.Position >= 0 && e.Position < state.Exam.Questions.Length =>
                state with
                {
                    Position = e.Position,
                },
            ExamSubmitted => Submit(state),
            _ => state,
        };

    public static Reviewing Review(Grading grading, ImmutableArray<EssayGrade> grades) =>
        new(grading.Exam, grading.Answers, grading.Mode, grades) { Unsure = grading.Unsure };

    private static StudyState Submit(Taking state)
    {
        var mode = state is Practicing ? ExamMode.Practice : ExamMode.Mock;
        var hasText = state
            .Exam.Questions.OfType<EssayQuestion>()
            .Any(essay => state.Answers.GetValueOrDefault(essay.Id)?.HasText == true);
        var grading = new Grading(state.Exam, state.Answers, mode) { Unsure = state.Unsure };
        return hasText ? grading : Review(grading, []);
    }
}
