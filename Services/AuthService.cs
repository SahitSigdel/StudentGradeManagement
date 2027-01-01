using StudentGradeManagement.Models;

namespace StudentGradeManagement.Services;

public class AuthService
{
    private readonly DatabaseService _database;

    public AuthService(DatabaseService database)
    {
        _database = database;
    }

    public UserAccount? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    public async Task<(bool Success, string Error)> LoginAsync(string username, string secret)
    {
        username = username?.Trim() ?? string.Empty;
        secret = secret?.Trim() ?? string.Empty;

        if (username.Length == 0 || secret.Length == 0)
        {
            return (false, "Enter your username and password or PIN.");
        }

        UserAccount? user;
        try
        {
            user = await _database.FindUserAsync(username);
        }
        catch (Exception ex)
        {
            return (false, $"Database error: {ex.Message}");
        }

        if (user is null)
        {
            return (false, "Invalid username or password/PIN.");
        }

        var isPin = secret.Length is >= 4 and <= 6 && secret.All(char.IsDigit);
        var valid = isPin
            ? PasswordHasher.Verify(secret, user.PinSalt, user.PinHash)
            : PasswordHasher.Verify(secret, user.PasswordSalt, user.PasswordHash);

        if (!valid)
        {
            return (false, "Invalid username or password/PIN.");
        }

        CurrentUser = user;
        return (true, string.Empty);
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
