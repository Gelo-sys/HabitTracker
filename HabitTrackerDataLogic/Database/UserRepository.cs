using MySqlConnector;

namespace HabitTracker
{
    public class UserRepository
    {
        public User? FindUser(string username)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "SELECT username, password_hash, salt, iterations, created_at " +
                "FROM users WHERE username = @username LIMIT 1", connection);
            command.Parameters.AddWithValue("@username", username);

            using var reader = command.ExecuteReader();
            return reader.Read() ? ReadUser(reader) : null;
        }

        public void AddUser(User user)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "INSERT INTO users (username, password_hash, salt, iterations, created_at) " +
                "VALUES (@username, @hash, @salt, @iterations, @createdAt)", connection);
            command.Parameters.AddWithValue("@username", user.Username);
            command.Parameters.AddWithValue("@hash", user.PasswordHash);
            command.Parameters.AddWithValue("@salt", user.Salt);
            command.Parameters.AddWithValue("@iterations", user.Iterations);
            command.Parameters.AddWithValue("@createdAt", user.CreatedAt);
            command.ExecuteNonQuery();
        }

        private static User ReadUser(MySqlDataReader reader)
        {
            return new User
            {
                Username = reader.GetString(0),
                PasswordHash = reader.GetString(1),
                Salt = reader.GetString(2),
                Iterations = reader.GetInt32(3),
                CreatedAt = reader.GetDateTime(4)
            };
        }
    }
}
