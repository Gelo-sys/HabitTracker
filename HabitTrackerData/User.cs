namespace HabitTracker
{
    public class User
    {
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Salt { get; set; } = "";
        public int Iterations { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
