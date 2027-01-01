namespace StudentGradeManagement.Models;

/// <summary>One student record stored in the Students table.</summary>
public class Student
{
    public static IReadOnlyList<string> Genders { get; } = ["Female", "Male", "Other"];

    public int StudentId { get; set; }

    /// <summary>The school's unique student number, for example STU-2026-001.</summary>
    public string StudentNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Gender { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Programme { get; set; } = "";
    public DateTime EnrollmentDate { get; set; } = DateTime.Today;
}
