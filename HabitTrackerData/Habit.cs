namespace HabitTracker
{
    public static class HabitModes
    {
        public const string Keep = "Keep";
        public const string Stop = "Stop";
    }

    public class Habit
    {
        public string Username { get; set; } = "";
        public string Name { get; set; } = "";
        public string Mode { get; set; } = HabitModes.Keep;
        public string Color { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
