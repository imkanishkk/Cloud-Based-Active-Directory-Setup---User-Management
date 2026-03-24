using System.Security.Cryptography;

namespace CloudDirectory.Api.Security;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        using var deriveBytes = new Rfc2898DeriveBytes(password, 16, 100_000, HashAlgorithmName.SHA256);
        var salt = Convert.ToBase64String(deriveBytes.Salt);
        var hash = Convert.ToBase64String(deriveBytes.GetBytes(32));
        return $"{salt}:{hash}";
    }

    public static bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split(':', 2);
        if (parts.Length != 2)
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[0]);
        using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        var hash = Convert.ToBase64String(deriveBytes.GetBytes(32));
        return hash == parts[1];
    }
}
