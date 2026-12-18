using MySqlConnector;

namespace HabitTracker
{
    public class HabitRepository
    {
        private const string SelectHabits =
            "SELECT u.username, h.name, h.mode, h.color, h.created_at " +
            "FROM habits h JOIN users u ON u.id = h.user_id ";

        public List<Habit> GetHabitsFor(string username)
        {
            var habits = new List<Habit>();

            using var connection = Database.Open();
            using var command = new MySqlCommand(SelectHabits + "WHERE u.username = @username ORDER BY h.id", connection);
            command.Parameters.AddWithValue("@username", username);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                habits.Add(new Habit
                {
                    Username = reader.GetString(0),
                    Name = reader.GetString(1),
                    Mode = reader.GetString(2),
                    Color = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                });
            }

            return habits;
        }

        public bool Exists(string username, string name)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "SELECT COUNT(*) FROM habits h JOIN users u ON u.id = h.user_id " +
                "WHERE u.username = @username AND h.name = @name", connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@name", name);

            return Convert.ToInt64(command.ExecuteScalar()) > 0;
        }

        public void Add(Habit habit)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "INSERT INTO habits (user_id, name, mode, color, created_at) " +
                "SELECT id, @name, @mode, @color, @createdAt FROM users WHERE username = @username", connection);
            command.Parameters.AddWithValue("@username", habit.Username);
            command.Parameters.AddWithValue("@name", habit.Name);
            command.Parameters.AddWithValue("@mode", habit.Mode);
            command.Parameters.AddWithValue("@color", habit.Color);
            command.Parameters.AddWithValue("@createdAt", habit.CreatedAt);
            command.ExecuteNonQuery();
        }

        public void Rename(string username, string oldName, string newName)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "UPDATE habits h JOIN users u ON u.id = h.user_id " +
                "SET h.name = @newName WHERE u.username = @username AND h.name = @oldName", connection);
            command.Parameters.AddWithValue("@newName", newName);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@oldName", oldName);
            command.ExecuteNonQuery();
        }

        public bool Remove(string username, string name)
        {
            using var connection = Database.Open();
            using var command = new MySqlCommand(
                "DELETE h FROM habits h JOIN users u ON u.id = h.user_id " +
                "WHERE u.username = @username AND h.name = @name", connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@name", name);

            return command.ExecuteNonQuery() > 0;
        }
    }
}
