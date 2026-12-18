using MySqlConnector;

namespace HabitTracker
{
    public class HabitLogRepository
    {
        private const string SelectLogs =
            "SELECT u.username, h.name, hl.log_date, hl.note, hl.logged_at " +
            "FROM habit_logs hl " +
            "JOIN habits h ON h.id = hl.habit_id " +
            "JOIN users u ON u.id = h.user_id ";

        public HabitLog? Find(string username, string habitName, DateOnly date)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                SelectLogs + "WHERE u.username = @username AND h.name = @habit AND hl.log_date = @date LIMIT 1",
                connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@habit", habitName);
            command.Parameters.AddWithValue("@date", date.ToDateTime(TimeOnly.MinValue));

            using var reader = command.ExecuteReader();
            return reader.Read() ? ReadLog(reader) : null;
        }

        public List<HabitLog> GetLogsFor(string username, string habitName)
        {
            return Query(
                SelectLogs + "WHERE u.username = @username AND h.name = @habit ORDER BY hl.log_date",
                ("@username", username),
                ("@habit", habitName));
        }

        public List<HabitLog> GetAllFor(string username)
        {
            return Query(
                SelectLogs + "WHERE u.username = @username ORDER BY hl.log_date",
                ("@username", username));
        }

        public void Upsert(HabitLog log)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "INSERT INTO habit_logs (habit_id, log_date, note, logged_at) " +
                "SELECT h.id, @date, @note, @loggedAt FROM habits h JOIN users u ON u.id = h.user_id " +
                "WHERE u.username = @username AND h.name = @habit " +
                "ON DUPLICATE KEY UPDATE note = VALUES(note), logged_at = VALUES(logged_at)", connection);
            command.Parameters.AddWithValue("@username", log.Username);
            command.Parameters.AddWithValue("@habit", log.HabitName);
            command.Parameters.AddWithValue("@date", log.Date.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@note", (object?)log.Note ?? DBNull.Value);
            command.Parameters.AddWithValue("@loggedAt", log.LoggedAt);
            command.ExecuteNonQuery();
        }

        public bool Remove(string username, string habitName, DateOnly date)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "DELETE hl FROM habit_logs hl " +
                "JOIN habits h ON h.id = hl.habit_id " +
                "JOIN users u ON u.id = h.user_id " +
                "WHERE u.username = @username AND h.name = @habit AND hl.log_date = @date", connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@habit", habitName);
            command.Parameters.AddWithValue("@date", date.ToDateTime(TimeOnly.MinValue));

            return command.ExecuteNonQuery() > 0;
        }

        private static List<HabitLog> Query(string sql, params (string Name, object Value)[] parameters)
        {
            var logs = new List<HabitLog>();

            using var connection = Database.Open();
            using var command = new MySqlCommand(sql, connection);
            foreach (var (name, value) in parameters)
            {
                command.Parameters.AddWithValue(name, value);
            }

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                logs.Add(ReadLog(reader));
            }

            return logs;
        }

        private static HabitLog ReadLog(MySqlDataReader reader)
        {
            return new HabitLog
            {
                Username = reader.GetString(0),
                HabitName = reader.GetString(1),
                Date = DateOnly.FromDateTime(reader.GetDateTime(2)),
                Note = reader.IsDBNull(3) ? null : reader.GetString(3),
                LoggedAt = reader.GetDateTime(4)
            };
        }
    }
}
