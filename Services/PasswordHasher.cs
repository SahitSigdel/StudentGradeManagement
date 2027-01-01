using System.Security.Cryptography;

namespace StudentGradeManagement.Services;

public static class PasswordHasher
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public static string CreateSalt()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(SaltSize));
    }

    public static string Hash(string value, string saltBase64)
    {
        var salt = Convert.FromBase64String(saltBase64);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            value,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);
        return Convert.ToBase64String(hash);
    }

    public static bool Verify(string value, string saltBase64, string expectedHashBase64)
    {
        try
        {
            var actual = Convert.FromBase64String(Hash(value, saltBase64));
            var expected = Convert.FromBase64String(expectedHashBase64);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
