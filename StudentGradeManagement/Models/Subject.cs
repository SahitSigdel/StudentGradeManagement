namespace StudentGradeManagement.Models;

/// <summary>A subject that students are graded in, such as CS-201 Databases.</summary>
public class Subject
{
    public int SubjectId { get; set; }

    /// <summary>The unique subject code, for example CS-201.</summary>
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";

    public List<AssessmentComponent> Components { get; set; } = [];

    public int TotalWeight => Components.Sum(c => c.WeightPercent);
    public bool IsComplete => Components.Count > 0 && TotalWeight == 100;
}
