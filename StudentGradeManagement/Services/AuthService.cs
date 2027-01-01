using Microsoft.EntityFrameworkCore;
using StudentGradeManagement.Data;
using StudentGradeManagement.Models;

namespace StudentGradeManagement.Services;

/// <summary>Handles the teacher account: setup, login, lock, logout and recovery.</summary>
public class AuthService(ApplicationDbContext database)
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan WaitAfterFailures = TimeSpan.FromSeconds(30);

    private int failedAttempts;
    private DateTime blockedUntil;

    public bool IsLoggedIn { get; private set; }
    public bool IsLocked { get; private set; }

    /// <summary>Tells the layout to redraw after login, lock or logout.</summary>
    public event Action? Changed;

    public bool HasAccount => database.Users.Any();
    public string Username => GetUser().Username;
    public string SecurityQuestion => GetUser().SecurityQuestion;

    public void CreateAccount(string username, string password, string pin, string question, string answer)
    {
        if (HasAccount)
            throw new AppException("An account already exists on this computer.");
        if (string.IsNullOrWhiteSpace(username))
            throw new AppException("Enter a username.");
        if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(answer))
            throw new AppException("Enter a security question and an answer.");
        CheckPassword(password);
        CheckPin(pin);

        database.Users.Add(new User
        {
            Username = username.Trim(),
            PasswordHash = PasswordHasher.Hash(password),
            PinHash = PasswordHasher.Hash(pin),
            Role = User.TeacherRole,
            SecurityQuestion = question.Trim(),
            SecurityAnswerHash = PasswordHasher.Hash(CleanAnswer(answer))
        });
        database.SaveChanges();
    }

    public void LoginWithPassword(string username, string password)
    {
        var user = GetUser();
        var isCorrect = string.Equals(username.Trim(), user.Username, StringComparison.OrdinalIgnoreCase)
                        && PasswordHasher.Verify(password, user.PasswordHash);
        CheckAttempt(isCorrect, "The username or password is not correct.");
        OpenSession();
    }

    /// <summary>Used by the Quick PIN login and by the lock screen.</summary>
    public void LoginWithPin(string pin)
    {
        CheckAttempt(PasswordHasher.Verify(pin, GetUser().PinHash), "The PIN is not correct.");
        OpenSession();
    }

    public void Lock()
    {
        IsLocked = true;
        Changed?.Invoke();
    }

    public void Logout()
    {
        IsLoggedIn = false;
        IsLocked = false;
        Changed?.Invoke();
    }

    /// <summary>Changes the password, the PIN or both. An empty value is left as it was.</summary>
    public void ChangeCredentials(string currentPassword, string newPassword, string newPin)
    {
        var user = GetUser();
        CheckAttempt(PasswordHasher.Verify(currentPassword, user.PasswordHash), "The current password is not correct.");
        SaveCredentials(user, newPassword, newPin);
    }

    /// <summary>Forgot password: the security answer proves who the teacher is, then only the password changes.</summary>
    public void ResetPassword(string answer, string newPassword)
    {
        if (newPassword == "")
            throw new AppException("Enter a new password.");
        ResetCredentials(answer, newPassword, "");
    }

    /// <summary>Forgot PIN: the security answer proves who the teacher is, then only the PIN changes.</summary>
    public void ResetPin(string answer, string newPin)
    {
        if (newPin == "")
            throw new AppException("Enter a new PIN.");
        ResetCredentials(answer, "", newPin);
    }

    /// <summary>Resets the password, the PIN or both after the security answer is checked.</summary>
    public void ResetCredentials(string answer, string newPassword, string newPin)
    {
        var user = GetUser();
        CheckAttempt(PasswordHasher.Verify(CleanAnswer(answer), user.SecurityAnswerHash), "The security answer is not correct.");
        SaveCredentials(user, newPassword, newPin);
    }

    private void SaveCredentials(User user, string newPassword, string newPin)
    {
        if (newPassword == "" && newPin == "")
            throw new AppException("Enter a new password, a new PIN or both.");

        // Check both before changing either of them.
        if (newPassword != "") CheckPassword(newPassword);
        if (newPin != "") CheckPin(newPin);

        if (newPassword != "") user.PasswordHash = PasswordHasher.Hash(newPassword);
        if (newPin != "") user.PinHash = PasswordHasher.Hash(newPin);
        database.Users.Update(user);
        database.SaveChanges();
    }

    /// <summary>Slows down guessing: five wrong tries means a 30 second wait.</summary>
    private void CheckAttempt(bool isCorrect, string errorMessage)
    {
        if (DateTime.Now < blockedUntil)
            throw new AppException("Too many wrong attempts. Wait 30 seconds and try again.");

        if (isCorrect)
        {
            failedAttempts = 0;
            return;
        }

        failedAttempts++;
        if (failedAttempts >= MaxFailedAttempts)
        {
            failedAttempts = 0;
            blockedUntil = DateTime.Now + WaitAfterFailures;
        }
        throw new AppException(errorMessage);
    }

    private void OpenSession()
    {
        IsLoggedIn = true;
        IsLocked = false;
        Changed?.Invoke();
    }

    private User GetUser() =>
        database.Users.AsNoTracking().OrderBy(u => u.UserId).FirstOrDefault()
        ?? throw new AppException("Create an account first.");

    private static string CleanAnswer(string answer) => answer.Trim().ToLowerInvariant();

    private static void CheckPassword(string password)
    {
        if (password.Length < 8)
            throw new AppException("The password must have at least 8 characters.");
    }

    private static void CheckPin(string pin)
    {
        if (pin.Length is < 4 or > 6 || !pin.All(char.IsAsciiDigit))
            throw new AppException("The PIN must be 4 to 6 digits.");
    }
}
