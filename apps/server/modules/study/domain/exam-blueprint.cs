namespace ExamTrainer.Study.Domain;

public sealed record ExamBlueprint(
    int Choices,
    int Essays,
    double ChoicePoints,
    double EssayPoints,
    double WrongAnswerPenalty,
    int Minutes
)
{
    private const int CoastalQuestionsPerImage = 3;
    private const int QuestionsPerImage = 5;

    public bool HasPractical => Choices == 0;

    public int Images =>
        HasPractical
            ? (Essays + CoastalQuestionsPerImage - 1) / CoastalQuestionsPerImage
            : (Choices + Essays) / QuestionsPerImage;

    private const double OneThird = 1.0 / 3;
    private const int CoastalQuestions = 6;
    private const double MaximumScore = 10;

    private static ExamBlueprint FullFor(Subject subject) =>
        subject switch
        {
            Subject.CoastalPlanning => new(
                0,
                CoastalQuestions,
                0,
                MaximumScore / CoastalQuestions,
                0,
                120
            ),
            Subject.PhysicalOceanography => new(30, 1, 7.5, 2.5, OneThird, 120),
            Subject.CetaceanBiology => new(32, 2, 5, 2.5, OneThird, 120),
            _ => throw new ArgumentOutOfRangeException(nameof(subject)),
        };

    public static ExamBlueprint For(ExamRequest request)
    {
        var full = FullFor(request.Subject);
        if (request.Format == ExamFormat.Full)
            return full;
        return request.Subject == Subject.CoastalPlanning
            ? full with { Essays = 3, Minutes = 25 }
            : full with { Choices = 10, Essays = 1, Minutes = 25 };
    }
}
