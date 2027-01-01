using SQLite;

namespace StudentGradeManagement.Models;

[Table("users_auth")]
public class UserAccount
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed(Unique = true), NotNull]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string PasswordHash { get; set; } = string.Empty;

    [NotNull]
    public string PasswordSalt { get; set; } = string.Empty;

    [NotNull]
    public string PinHash { get; set; } = string.Empty;

    [NotNull]
    public string PinSalt { get; set; } = string.Empty;

    public string SecurityQuestion { get; set; } = string.Empty;

    public string SecurityAnswerHash { get; set; } = string.Empty;

    public string SecurityAnswerSalt { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
