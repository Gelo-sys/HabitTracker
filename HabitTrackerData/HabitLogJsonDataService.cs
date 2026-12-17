using System.Text.Json;

namespace HabitTracker
{
    public class HabitLogJsonDataService
    {
        private List<HabitLog> logs = new List<HabitLog>();
        private readonly string jsonFilePath;

        public HabitLogJsonDataService()
        {
            jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs.json");

            if (!File.Exists(jsonFilePath))
            {
                File.WriteAllText(jsonFilePath, "[]");
            }

            LoadFromJson();
        }

        private void LoadFromJson()
        {
            string content = File.ReadAllText(jsonFilePath);
            logs = JsonSerializer.Deserialize<List<HabitLog>>(content) ?? new List<HabitLog>();
        }

        private void SaveToJson()
        {
            string content = JsonSerializer.Serialize(logs, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonFilePath, content);
        }

        public HabitLog? Find(string username, string habitName, DateOnly date)
        {
            return logs.FirstOrDefault(l =>
                l.Date == date &&
                l.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                l.HabitName.Equals(habitName, StringComparison.OrdinalIgnoreCase));
        }

        public List<HabitLog> GetLogsFor(string username, string habitName)
        {
            return logs.Where(l =>
                l.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                l.HabitName.Equals(habitName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<HabitLog> GetAllFor(string username)
        {
            return logs.Where(l => l.Username.Equals(username, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void Upsert(HabitLog log)
        {
            HabitLog? existing = Find(log.Username, log.HabitName, log.Date);

            if (existing == null)
            {
                logs.Add(log);
            }
            else
            {
                existing.Note = log.Note;
                existing.LoggedAt = log.LoggedAt;
            }

            SaveToJson();
        }

        public bool Remove(string username, string habitName, DateOnly date)
        {
            HabitLog? existing = Find(username, habitName, date);
            if (existing == null)
            {
                return false;
            }

            logs.Remove(existing);
            SaveToJson();
            return true;
        }

        public void RenameHabit(string username, string oldName, string newName)
        {
            foreach (HabitLog log in GetLogsFor(username, oldName))
            {
                log.HabitName = newName;
            }

            SaveToJson();
        }

        public void RemoveAllFor(string username, string habitName)
        {
            logs.RemoveAll(l =>
                l.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                l.HabitName.Equals(habitName, StringComparison.OrdinalIgnoreCase));

            SaveToJson();
        }
    }
}
