using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public sealed record GuessResult(int Correct, int Wrong, double Points)
{
    public static GuessResult? Of(
        Exam exam,
        ImmutableDictionary<string, Answer> answers,
        ImmutableHashSet<string> unsure
    )
    {
        var choices = exam.Questions.OfType<ChoiceQuestion>().ToList();
        var guessed = choices
            .Where(choice => unsure.Contains(choice.Id) && answers.ContainsKey(choice.Id))
            .ToList();
        if (guessed.Count == 0)
            return null;
        var correct = guessed.Count(choice => answers[choice.Id].Choice == choice.CorrectIndex);
        var wrong = guessed.Count - correct;
        var pointsPerChoice = exam.ChoicePoints / choices.Count;
        return new(correct, wrong, (correct - wrong * exam.WrongAnswerPenalty) * pointsPerChoice);
    }
}
