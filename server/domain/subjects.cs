namespace ExamTrainer.Domain;

public static class Subjects
{
    public static readonly Subject[] All = Enum.GetValues<Subject>();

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
