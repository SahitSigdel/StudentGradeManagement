namespace StudentGradeManagement.Models;

/// <summary>The single teacher account that can sign in.</summary>
public class User
{
    public const string TeacherRole = "Teacher";

    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";

    /// <summary>The PIN is never stored as typed; only its salted hash is saved.</summary>
    public string PinHash { get; set; } = "";
    public string Role { get; set; } = TeacherRole;
    public string SecurityQuestion { get; set; } = "";
    public string SecurityAnswerHash { get; set; } = "";
}
