using System.Text.Json;

namespace HabitTracker
{
    public class UserJsonDataService
    {
        private List<User> users = new List<User>();
        private readonly string jsonFilePath;

        public UserJsonDataService()
        {
            jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Users.json");

            if (!File.Exists(jsonFilePath))
            {
                File.WriteAllText(jsonFilePath, "[]");
            }

            LoadFromJson();
        }

        private void LoadFromJson()
        {
            string content = File.ReadAllText(jsonFilePath);
            try
            {
                users = JsonSerializer.Deserialize<List<User>>(content) ?? new List<User>();
            }
            catch (JsonException)
            {
                users = new List<User>();
            }
        }

        private void SaveToJson()
        {
            string content = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonFilePath, content);
        }

        public List<User> GetAllUsers()
        {
            return users;
        }

        public User? FindUser(string username)
        {
            return users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public void AddUser(User user)
        {
            users.Add(user);
            SaveToJson();
        }
    }
}
