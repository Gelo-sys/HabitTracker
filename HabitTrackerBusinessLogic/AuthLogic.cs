using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace HabitTracker
{
    public class AuthLogic
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int DefaultIterations = 210000;
        private const int MinPasswordLength = 6;

        private static readonly Regex UsernamePattern = new Regex("^[A-Za-z0-9_]{3,20}$");

        private UserJsonDataService userService = new UserJsonDataService();

        public AuthResult Register(string username, string password, string confirmPassword)
        {
            username = (username ?? "").Trim();
            password ??= "";

            if (!UsernamePattern.IsMatch(username))
            {
                return new AuthResult(false, "Username must be 3-20 characters: letters, numbers or underscore.");
            }

            if (password.Length < MinPasswordLength)
            {
                return new AuthResult(false, $"Password must be at least {MinPasswordLength} characters.");
            }

            if (password != confirmPassword)
            {
                return new AuthResult(false, "Passwords do not match.");
            }

            if (userService.FindUser(username) != null)
            {
                return new AuthResult(false, "That username is already taken.");
            }

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = HashPassword(password, salt, DefaultIterations);

            userService.AddUser(new User
            {
                Username = username,
                Salt = Convert.ToBase64String(salt),
                PasswordHash = Convert.ToBase64String(hash),
                Iterations = DefaultIterations,
                CreatedAt = DateTime.Now
            });

            return new AuthResult(true, "Account created.", username);
        }

        public AuthResult Login(string username, string password)
        {
            username = (username ?? "").Trim();
            password ??= "";

            const string failMessage = "Incorrect username or password.";

            if (username.Length == 0 || password.Length == 0)
            {
                return new AuthResult(false, "Enter your username and password.");
            }

            User? user = userService.FindUser(username);

            if (user == null)
            {
                HashPassword(password, new byte[SaltSize], DefaultIterations);
                return new AuthResult(false, failMessage);
            }

            byte[] salt = Convert.FromBase64String(user.Salt);
            byte[] expected = Convert.FromBase64String(user.PasswordHash);
            byte[] actual = HashPassword(password, salt, user.Iterations);

            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
            {
                return new AuthResult(false, failMessage);
            }

            return new AuthResult(true, "Welcome back!", user.Username);
        }

        private static byte[] HashPassword(string password, byte[] salt, int iterations)
        {
            return Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, HashSize);
        }
    }
}
