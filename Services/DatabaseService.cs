using SQLite;
using StudentGradeManagement.Models;

namespace StudentGradeManagement.Services;

public class DatabaseService
{
    public const string DefaultUsername = "admin_teacher";
    public const string DefaultPassword = "admin123";
    public const string DefaultPin = "1234";
    public const string DefaultSecurityQuestion = "What was the name of your first school?";
    public const string DefaultSecurityAnswer = "greenwood";

    private readonly SQLiteAsyncConnection _connection;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _initialized;

    public string DatabasePath { get; }

    public DatabaseService()
    {
        DatabasePath = ResolveDatabasePath();
        _connection = new SQLiteAsyncConnection(
            DatabasePath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
    }

    private static string ResolveDatabasePath()
    {
        // During development, keep sgms.db3 beside the project file so it is easy to find.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "StudentGradeManagement.csproj")))
            {
                return Path.Combine(dir.FullName, "sgms.db3");
            }

            dir = dir.Parent;
        }

        // Fallback for a published/deployed app.
        return Path.Combine(FileSystem.AppDataDirectory, "sgms.db3");
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }

        await _initLock.WaitAsync();
        try
        {
            if (_initialized)
            {
                return;
            }

            await _connection.CreateTableAsync<UserAccount>();
            await SeedDefaultUserAsync();
            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private async Task SeedDefaultUserAsync()
    {
        var existing = await _connection.Table<UserAccount>()
            .Where(u => u.Username == DefaultUsername)
            .FirstOrDefaultAsync();

        if (existing is not null)
        {
            return;
        }

        var passwordSalt = PasswordHasher.CreateSalt();
        var pinSalt = PasswordHasher.CreateSalt();
        var answerSalt = PasswordHasher.CreateSalt();

        var user = new UserAccount
        {
            Username = DefaultUsername,
            PasswordSalt = passwordSalt,
            PasswordHash = PasswordHasher.Hash(DefaultPassword, passwordSalt),
            PinSalt = pinSalt,
            PinHash = PasswordHasher.Hash(DefaultPin, pinSalt),
            SecurityQuestion = DefaultSecurityQuestion,
            SecurityAnswerSalt = answerSalt,
            SecurityAnswerHash = PasswordHasher.Hash(DefaultSecurityAnswer, answerSalt)
        };

        await _connection.InsertAsync(user);
    }

    public async Task<UserAccount?> FindUserAsync(string username)
    {
        await InitializeAsync();

        var users = await _connection.Table<UserAccount>().ToListAsync();
        return users.FirstOrDefault(u =>
            string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public async Task<int> CountUsersAsync()
    {
        await InitializeAsync();
        return await _connection.Table<UserAccount>().CountAsync();
    }
}
