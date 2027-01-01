using System.Security.Cryptography;

namespace StudentGradeManagement.Services;

/// <summary>
/// Turns passwords and PINs into salted hashes, so the real values are never stored.
/// The saved format is "salt.hash".
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 210_000;

    public static string Hash(string value)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(CreateHash(value, salt))}";
    }

    public static bool Verify(string value, string savedValue)
    {
        var parts = savedValue.Split('.');
        if (parts.Length != 2)
            return false;

        var salt = Convert.FromBase64String(parts[0]);
        var expected = Convert.FromBase64String(parts[1]);
        return CryptographicOperations.FixedTimeEquals(CreateHash(value, salt), expected);
    }

    private static byte[] CreateHash(string value, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(value, salt, Iterations, HashAlgorithmName.SHA512, HashSize);
}
