using System.Security.Cryptography;
using System.Text;

namespace FuelGo.Api.Infrastructure.Security;

public class PasswordHasherService
{
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new Exception("Parol bo‘sh bo‘lishi mumkin emas");
        }

        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha256.ComputeHash(bytes);

        return Convert.ToBase64String(hashBytes);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hashedPassword))
        {
            return false;
        }

        var hashOfInput = HashPassword(password);

        return hashOfInput == hashedPassword;
    }
}