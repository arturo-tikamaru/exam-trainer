namespace ExamTrainer.Study.Domain;

public static class Subjects
{
    public static readonly Subject[] All = Enum.GetValues<Subject>();

    private static readonly TimeSpan SpanishWinter = TimeSpan.FromHours(1);

    public static DateTimeOffset ExamDayOf(Subject subject) =>
        subject switch
        {
            Subject.CoastalPlanning => new(2027, 1, 7, 0, 0, 0, SpanishWinter),
            Subject.PhysicalOceanography => new(2027, 1, 8, 0, 0, 0, SpanishWinter),
            Subject.CetaceanBiology => new(2027, 1, 12, 0, 0, 0, SpanishWinter),
            _ => throw new ArgumentOutOfRangeException(nameof(subject)),
        };

    public static bool IsOver(Subject subject, DateTimeOffset now) => now >= ExamDayOf(subject).AddDays(1);

    public static bool IsSameDay(DateTimeOffset one, DateTimeOffset other) =>
        one.ToOffset(SpanishWinter).Date == other.ToOffset(SpanishWinter).Date;

    public static string FolderOf(Subject subject) =>
        subject switch
        {
            Subject.CoastalPlanning => "coastal-planning",
            Subject.PhysicalOceanography => "physical-oceanography",
            Subject.CetaceanBiology => "cetacean-biology",
            _ => throw new ArgumentOutOfRangeException(nameof(subject)),
        };

    public static string TitleOf(Subject subject) =>
        subject switch
        {
            Subject.CoastalPlanning => "Planificación y Gestión Litoral",
            Subject.PhysicalOceanography => "Oceanografía Física",
            Subject.CetaceanBiology => "Biología de Cetáceos",
            _ => throw new ArgumentOutOfRangeException(nameof(subject)),
        };
}
