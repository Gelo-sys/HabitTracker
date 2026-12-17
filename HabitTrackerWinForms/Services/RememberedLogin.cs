using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace HabitTrackerWinForms;

public sealed record RememberedCredentials(string Username, string Password);

public static class RememberedLogin
{
    private static string FilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Remember.json");

    private sealed class Stored
    {
        public string Username { get; set; } = "";
        public string ProtectedPassword { get; set; } = "";
    }

    public static void Save(string username, string password)
    {
        byte[] secret = ProtectedData.Protect(Encoding.UTF8.GetBytes(password), null, DataProtectionScope.CurrentUser);

        var stored = new Stored
        {
            Username = username,
            ProtectedPassword = Convert.ToBase64String(secret)
        };

        File.WriteAllText(FilePath, JsonSerializer.Serialize(stored, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static RememberedCredentials? Load()
    {
        if (!File.Exists(FilePath)) return null;

        try
        {
            Stored? stored = JsonSerializer.Deserialize<Stored>(File.ReadAllText(FilePath));
            if (stored == null || stored.Username.Length == 0 || stored.ProtectedPassword.Length == 0)
            {
                return null;
            }

            byte[] plain = ProtectedData.Unprotect(
                Convert.FromBase64String(stored.ProtectedPassword), null, DataProtectionScope.CurrentUser);

            return new RememberedCredentials(stored.Username, Encoding.UTF8.GetString(plain));
        }
        catch (Exception ex) when (ex is JsonException or CryptographicException or FormatException)
        {
            return null;
        }
    }

    public static void Clear()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
        }
    }
}
