namespace Pioneersacademy.Infrastractures;

public class EncryptionHandler
{
    public static string Hash(string plainText)
    {
        return BCrypt.Net.BCrypt.HashPassword(plainText);
    }

    public static bool Verify(string plainText, string hashedText)
    {
        return BCrypt.Net.BCrypt.Verify(plainText, hashedText);
    }
}
