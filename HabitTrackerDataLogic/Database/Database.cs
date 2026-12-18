using MySqlConnector;

namespace HabitTracker
{
    public static class Database
    {
        public const string EnvironmentVariable = "HABIT_TRACKER_CONNECTION";

        public static string ConnectionString =>
            Environment.GetEnvironmentVariable(EnvironmentVariable)
            ?? throw new InvalidOperationException(
                $"The {EnvironmentVariable} environment variable is not set. See README.md for setup steps.");

        public static MySqlConnection Open()
        {
            var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}