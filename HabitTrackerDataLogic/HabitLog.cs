namespace HabitTracker
{
    public class HabitLog
    {
        public string Username { get; set; } = "";
        public string HabitName { get; set; } = "";
        public DateOnly Date { get; set; }
        public string? Note { get; set; }
        public DateTime LoggedAt { get; set; }
    }
}
