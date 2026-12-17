using System.Text.Json;

namespace HabitTracker
{
    public class HabitJsonDataService
    {
        private List<Habit> habits = new List<Habit>();
        private readonly string jsonFilePath;

        public HabitJsonDataService()
        {
            jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Habit.json");

            if (!File.Exists(jsonFilePath))
            {
                File.WriteAllText(jsonFilePath, "[]");
            }

            LoadFromJson();
        }

        private void LoadFromJson()
        {
            string content = File.ReadAllText(jsonFilePath);
            habits = JsonSerializer.Deserialize<List<Habit>>(content) ?? new List<Habit>();
        }

        private void SaveToJson()
        {
            string content = JsonSerializer.Serialize(habits, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonFilePath, content);
        }

        private Habit? Find(string username, string name)
        {
            return habits.FirstOrDefault(h =>
                h.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                h.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public List<Habit> GetHabitsFor(string username)
        {
            return habits
                .Where(h => h.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool Exists(string username, string name)
        {
            return Find(username, name) != null;
        }

        public void Add(Habit habit)
        {
            habits.Add(habit);
            SaveToJson();
        }

        public void Rename(string username, string oldName, string newName)
        {
            Habit? habit = Find(username, oldName);
            if (habit == null)
            {
                return;
            }

            habit.Name = newName;
            SaveToJson();
        }

        public bool Remove(string username, string name)
        {
            Habit? habit = Find(username, name);
            if (habit == null)
            {
                return false;
            }

            habits.Remove(habit);
            SaveToJson();
            return true;
        }
    }
}
