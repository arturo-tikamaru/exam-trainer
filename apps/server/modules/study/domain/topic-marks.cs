namespace ExamTrainer.Study.Domain;

public sealed record TopicMark(string Topic, double Lost);

public static class TopicMarks
{
    private const int MinimumQuestions = 2;
    private const int RecentQuestions = 6;
    private const double LostWhenUnsure = 0.5;

    public static string? WeakestOf(IEnumerable<TopicMark> newestFirst) =>
        newestFirst
            .GroupBy(mark => mark.Topic)
            .Select(topic => (topic.Key, Marks: topic.Take(RecentQuestions).ToList()))
            .Where(topic => topic.Marks.Count >= MinimumQuestions)
            .Select(topic => (topic.Key, Lost: topic.Marks.Average(mark => mark.Lost)))
            .Where(topic => topic.Lost > 0)
            .OrderByDescending(topic => topic.Lost)
            .FirstOrDefault()
            .Key;

    public static IEnumerable<TopicMark> Of(Reviewing review, Func<Question, string?> topicOf)
    {
        if (review.Answers.IsEmpty)
            return [];
        return review
            .Exam.Questions.Zip(review.Result.Questions)
            .Select(pair => (Topic: topicOf(pair.First), Lost: LostIn(review, pair.First, pair.Second)))
            .Where(mark => mark.Topic is not null)
            .Select(mark => new TopicMark(mark.Topic!, mark.Lost));
    }

    private static double LostIn(Reviewing review, Question question, QuestionResult result) =>
        (question, result.Outcome) switch
        {
            (EssayQuestion essay, Outcome.Graded) => 1 - result.Points / essay.Points,
            (_, Outcome.Correct) => review.Unsure?.Contains(question.Id) == true ? LostWhenUnsure : 0,
            _ => 1,
        };
}
