using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public static class ReportTarget
{
    public static Exam? ExamOf(StudyState state) =>
        (state as Taking)?.Exam ?? (state as Reviewing)?.Exam;

    public static Subject SubjectOf(StudyState state) =>
        ExamOf(state)?.Subject ?? ((StudyingCards)state).Subject;

    public static Question? QuestionOf(StudyState state, string id) =>
        ExamOf(state)?.Questions.FirstOrDefault(question => question.Id == id);

    public static Content? ContentOf(StudyState state, string id) =>
        state is StudyingCards cards
            ? cards.Queue.Find(card => card.Id == id) is { } card
                ? new(card.Front, [card.Back])
                : null
            : QuestionOf(state, id) switch
            {
                ChoiceQuestion choice => new(
                    choice.Prompt,
                    [.. choice.Options.Select((text, index) => Mark(text, index == choice.CorrectIndex))]
                ),
                EssayQuestion essay => new(essay.Prompt, KeyPointsOf(state, essay)),
                _ => null,
            };

    public static StudyState Correct(StudyState state, Verdict verdict) =>
        (state, verdict) switch
        {
            (Taking taking, { Question: { } question }) => taking with
            {
                Exam = Replace(taking.Exam, question),
                Answers = KeepAnswer(taking.Exam, taking.Answers, question),
            },
            (Reviewing review, { Question: { } question }) => review with
            {
                Exam = Replace(review.Exam, question),
                Answers = KeepAnswer(review.Exam, review.Answers, question),
                Grades = Regrade(review.Grades, question.Id, verdict.Grade),
            },
            (Reviewing review, { Grade: { } grade }) => review with
            {
                Grades = Regrade(review.Grades, grade.QuestionId, grade),
            },
            (StudyingCards cards, { Card: { } card }) => cards with
            {
                Queue = cards.Queue.ConvertAll(other => other.Id == card.Id ? card : other),
            },
            _ => state,
        };

    private static Exam Replace(Exam exam, Question question) =>
        exam with
        {
            Questions = [.. exam.Questions.Select(other => other.Id == question.Id ? question : other)],
        };

    private static ImmutableDictionary<string, Answer> KeepAnswer(
        Exam exam,
        ImmutableDictionary<string, Answer> answers,
        Question corrected
    )
    {
        var original = exam.Questions.First(question => question.Id == corrected.Id);
        var isSameTask = (original, corrected) switch
        {
            (ChoiceQuestion before, ChoiceQuestion after) => before.Options.SequenceEqual(after.Options),
            _ => original.Prompt == corrected.Prompt,
        };
        return isSameTask ? answers : answers.Remove(corrected.Id);
    }

    private static ImmutableArray<EssayGrade> Regrade(
        ImmutableArray<EssayGrade> grades,
        string questionId,
        EssayGrade? grade
    )
    {
        var others = grades.Where(other => other.QuestionId != questionId);
        return grade is null ? [.. others] : [.. others, grade];
    }

    private static ImmutableArray<string> KeyPointsOf(StudyState state, EssayQuestion essay)
    {
        var covered = (state as Reviewing)
            ?.Grades.FirstOrDefault(grade => grade.QuestionId == essay.Id)
            ?.CoveredKeyPoints;
        return [.. essay.KeyPoints.Select((text, index) => Mark(text, covered?.Contains(index) == true))];
    }

    private static string Mark(string text, bool isRight) => isRight ? $"✓ {text}" : text;
}
