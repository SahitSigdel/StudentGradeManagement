namespace StudentGradeManagement.Models;

/// <summary>One graded component of a subject, such as Coursework or Unseen Exam.</summary>
public class AssessmentComponent
{
    public static IReadOnlyList<string> Types { get; } =
    [
        "Coursework",
        "Practical Exam",
        "Group Coursework",
        "Unseen Exam"
    ];

    public int ComponentId { get; set; }
    public int SubjectId { get; set; }

    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int MaxMarks { get; set; }
    public int WeightPercent { get; set; }

    public Subject? Subject { get; set; }
}
